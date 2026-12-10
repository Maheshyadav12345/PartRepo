USE ParkWiseDB;
GO

-- Available slots at one location for a requested time range (overlap rule)
CREATE OR ALTER PROCEDURE usp_GetAvailableSlots
    @LocationId INT,
    @StartTime DATETIME2,
    @EndTime DATETIME2,
    @SlotType VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SlotId, s.SlotNumber, s.SlotType
    FROM ParkingSlots s
    WHERE s.LocationId = @LocationId
      AND s.IsActive = 1
      AND (@SlotType IS NULL OR s.SlotType = @SlotType)
      AND NOT EXISTS
      (
          SELECT 1 FROM Reservations r
          WHERE r.SlotId = s.SlotId
            AND r.Status IN ('Confirmed', 'CheckedIn')
            AND r.StartTime < @EndTime
            AND r.EndTime > @StartTime
      )
    ORDER BY s.SlotNumber;
END
GO

-- Locations (optionally by city) with free / total slot counts for the requested range
CREATE OR ALTER PROCEDURE usp_GetLocationAvailability
    @City NVARCHAR(100) = NULL,
    @StartTime DATETIME2,
    @EndTime DATETIME2,
    @SlotType VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LocationId, l.LocationName, l.Address, l.City, l.HourlyRate,
        (SELECT COUNT(*) FROM ParkingSlots s
          WHERE s.LocationId = l.LocationId AND s.IsActive = 1
            AND (@SlotType IS NULL OR s.SlotType = @SlotType)) AS TotalSlots,
        (SELECT COUNT(*) FROM ParkingSlots s
          WHERE s.LocationId = l.LocationId AND s.IsActive = 1
            AND (@SlotType IS NULL OR s.SlotType = @SlotType)
            AND NOT EXISTS (SELECT 1 FROM Reservations r
                            WHERE r.SlotId = s.SlotId
                              AND r.Status IN ('Confirmed','CheckedIn')
                              AND r.StartTime < @EndTime AND r.EndTime > @StartTime)) AS AvailableSlots
    FROM ParkingLocations l
    WHERE l.IsActive = 1 AND (@City IS NULL OR l.City = @City)
    ORDER BY l.City, l.LocationName;
END
GO

CREATE OR ALTER PROCEDURE usp_GetDashboardStats
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*) FROM ParkingLocations WHERE IsActive = 1) AS TotalLocations,
        (SELECT COUNT(*) FROM ParkingSlots WHERE IsActive = 1) AS TotalSlots,
        (SELECT COUNT(*) FROM Reservations
          WHERE CAST(StartTime AS DATE) = CAST(SYSDATETIME() AS DATE) AND Status <> 'Cancelled') AS TodayReservations,
        (SELECT COUNT(*) FROM Reservations WHERE Status = 'CheckedIn') AS VehiclesParked,
        (SELECT COUNT(*) FROM Users WHERE RoleId = 2) AS TotalCustomers,
        ISNULL((SELECT SUM(Amount) FROM Payments
                 WHERE PaymentStatus = 'Paid' AND CAST(PaidAt AS DATE) = CAST(SYSDATETIME() AS DATE)), 0) AS TodayRevenue,
        ISNULL((SELECT SUM(Amount) FROM Payments
                 WHERE PaymentStatus = 'Paid' AND YEAR(PaidAt) = YEAR(SYSDATETIME())
                   AND MONTH(PaidAt) = MONTH(SYSDATETIME())), 0) AS MonthRevenue;
END
GO

CREATE OR ALTER PROCEDURE usp_GetDailyRevenue @FromDate DATE, @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST(PaidAt AS DATE) AS RevenueDate, COUNT(*) AS PaymentCount, SUM(Amount) AS Revenue
    FROM Payments
    WHERE PaymentStatus = 'Paid' AND PaidAt >= @FromDate AND PaidAt < DATEADD(DAY, 1, @ToDate)
    GROUP BY CAST(PaidAt AS DATE)
    ORDER BY RevenueDate DESC;
END
GO

CREATE OR ALTER PROCEDURE usp_GetMonthlyRevenue @Year INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MONTH(PaidAt) AS MonthNo, DATENAME(MONTH, PaidAt) AS MonthName,
           COUNT(*) AS PaymentCount, SUM(Amount) AS Revenue
    FROM Payments
    WHERE PaymentStatus = 'Paid' AND YEAR(PaidAt) = @Year
    GROUP BY MONTH(PaidAt), DATENAME(MONTH, PaidAt)
    ORDER BY MONTH(PaidAt);
END
GO

CREATE OR ALTER PROCEDURE usp_GetTopLocations @FromDate DATE, @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (10) l.LocationName, l.City,
           COUNT(r.ReservationId) AS Bookings,
           ISNULL(SUM(CASE WHEN r.Status = 'Completed' THEN r.FinalAmount END), 0) AS Revenue
    FROM ParkingLocations l
    JOIN ParkingSlots s ON s.LocationId = l.LocationId
    JOIN Reservations r ON r.SlotId = s.SlotId
    WHERE r.Status <> 'Cancelled'
      AND r.StartTime >= @FromDate AND r.StartTime < DATEADD(DAY, 1, @ToDate)
    GROUP BY l.LocationId, l.LocationName, l.City
    ORDER BY Bookings DESC;
END
GO


SELECT name FROM sys.procedures ORDER BY name;



CREATE OR ALTER PROCEDURE dbo.usp_GetLocationAvailability
    @City NVARCHAR(100) = NULL,
    @StartTime DATETIME2,
    @EndTime DATETIME2,
    @SlotType VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LocationId, l.LocationName, l.Address, l.City, l.HourlyRate,
        (SELECT COUNT(*) FROM ParkingSlots s
          WHERE s.LocationId = l.LocationId AND s.IsActive = 1
            AND (@SlotType IS NULL OR s.SlotType = @SlotType)) AS TotalSlots,
        (SELECT COUNT(*) FROM ParkingSlots s
          WHERE s.LocationId = l.LocationId AND s.IsActive = 1
            AND (@SlotType IS NULL OR s.SlotType = @SlotType)
            AND NOT EXISTS (SELECT 1 FROM Reservations r
                            WHERE r.SlotId = s.SlotId
                              AND r.Status IN ('Confirmed','CheckedIn')
                              AND r.StartTime < @EndTime AND r.EndTime > @StartTime)) AS AvailableSlots
    FROM ParkingLocations l
    WHERE l.IsActive = 1 AND (@City IS NULL OR l.City = @City)
    ORDER BY l.City, l.LocationName;
END
GO







CREATE TABLE PasswordResetTokens
(
    TokenId   INT IDENTITY(1,1) PRIMARY KEY,
    UserId    INT NOT NULL,
    TokenHash CHAR(64) NOT NULL UNIQUE,
    ExpiresAt DATETIME2 NOT NULL,
    UsedAt    DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);



CREATE INDEX IX_ResetTokens_User ON PasswordResetTokens (UserId);
GO



