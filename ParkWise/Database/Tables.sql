/* ParkWiseDB - Tables.sql
   Run once in SSMS. To reset: DROP DATABASE ParkWiseDB and run again. */
IF DB_ID('ParkWiseDB') IS NULL CREATE DATABASE ParkWiseDB;
GO
USE ParkWiseDB;
GO

-- 1. Roles
CREATE TABLE Roles
(
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName VARCHAR(30) NOT NULL UNIQUE
);
INSERT INTO Roles (RoleName) VALUES ('Admin'), ('Customer'), ('Operator');
-- RoleId 1 = Admin, 2 = Customer, 3 = Operator (the application relies on these ids)

-- 2. Users
CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Phone VARCHAR(15),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

-- 3. Parking Locations
CREATE TABLE ParkingLocations
(
    LocationId INT IDENTITY(1,1) PRIMARY KEY,
    LocationName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(300) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    HourlyRate DECIMAL(10,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Location_Rate CHECK (HourlyRate > 0)
);

-- 4. Parking Slots
CREATE TABLE ParkingSlots
(
    SlotId INT IDENTITY(1,1) PRIMARY KEY,
    LocationId INT NOT NULL,
    SlotNumber VARCHAR(20) NOT NULL,
    SlotType VARCHAR(30) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (LocationId) REFERENCES ParkingLocations(LocationId),
    CONSTRAINT UQ_Location_Slot UNIQUE (LocationId, SlotNumber),
    CONSTRAINT CK_Slot_Type CHECK (SlotType IN ('Car','Bike','EV'))
);

-- 5. Vehicles
CREATE TABLE Vehicles
(
    VehicleId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    VehicleNumber VARCHAR(20) NOT NULL UNIQUE,
    VehicleType VARCHAR(30) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT CK_Vehicle_Type CHECK (VehicleType IN ('Car','Bike','EV'))
);

-- 6. Reservations
CREATE TABLE Reservations
(
    ReservationId INT IDENTITY(1,1) PRIMARY KEY,
    BookingReference VARCHAR(30) NOT NULL UNIQUE,
    UserId INT NOT NULL,
    SlotId INT NOT NULL,
    VehicleId INT NOT NULL,
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    HourlyRate DECIMAL(10,2) NOT NULL,
    EstimatedAmount DECIMAL(10,2) NOT NULL,
    FinalAmount DECIMAL(10,2) NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Confirmed',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (SlotId) REFERENCES ParkingSlots(SlotId),
    FOREIGN KEY (VehicleId) REFERENCES Vehicles(VehicleId),
    CONSTRAINT CK_Reservation_Time CHECK (EndTime > StartTime),
    CONSTRAINT CK_Reservation_Status CHECK (Status IN ('Confirmed','Cancelled','CheckedIn','Completed'))
);

-- 7. Payments (simulated - never store card data)
CREATE TABLE Payments
(
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    ReservationId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod VARCHAR(30) NOT NULL,
    PaymentStatus VARCHAR(20) NOT NULL,
    TransactionReference VARCHAR(100),
    PaidAt DATETIME2 NULL,
    FOREIGN KEY (ReservationId) REFERENCES Reservations(ReservationId),
    CONSTRAINT CK_Payment_Status CHECK (PaymentStatus IN ('Paid','Pending','Failed','Refunded'))
);

-- 8. Parking Logs
CREATE TABLE ParkingLogs
(
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    ReservationId INT NOT NULL UNIQUE,
    CheckInTime DATETIME2 NOT NULL,
    CheckOutTime DATETIME2 NULL,
    FOREIGN KEY (ReservationId) REFERENCES Reservations(ReservationId)
);
GO

-- Indexes (availability search + reports + "my bookings")
CREATE INDEX IX_ParkingSlots_Location   ON ParkingSlots (LocationId, IsActive);
CREATE INDEX IX_Reservations_SlotTime   ON Reservations (SlotId, Status, StartTime, EndTime);
CREATE INDEX IX_Reservations_VehicleTime ON Reservations (VehicleId, Status, StartTime, EndTime);
CREATE INDEX IX_Reservations_User       ON Reservations (UserId, StartTime DESC);
CREATE INDEX IX_Payments_PaidAt         ON Payments (PaidAt) INCLUDE (Amount, PaymentStatus);
GO
