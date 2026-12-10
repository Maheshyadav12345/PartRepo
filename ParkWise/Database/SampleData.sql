USE ParkWiseDB;
GO
/* Demo logins (change after first run):
   admin@parkwise.com    / Admin@123
   operator@parkwise.com / Operator@123
   customer@parkwise.com / Customer@123 */
INSERT INTO Users (RoleId, FullName, Email, PasswordHash, Phone) VALUES
    (1, N'Parking Admin', 'admin@parkwise.com', N'PBKDF2$100000$MQp4wKSMXY01Er5Ttlc0gA==$EqF4SktLTP0eLPaiz1H/zC3UN3lJ5MPLPyj56jI7+NQ=', '9000000001'),
    (3, N'Gate Operator', 'operator@parkwise.com', N'PBKDF2$100000$kTVVhpKNAdkiIVlmQTru6A==$8I+/X/N7nigDatP27PDcyJUSzlJ1q8dhcs3xeLI3ilw=', '9000000002'),
    (2, N'Demo Customer', 'customer@parkwise.com', N'PBKDF2$100000$EgRgTmxHI9FwVFn1TwjUdA==$kjLhXYsaYOjlNLmpqlkKKe3zrbosxiR4JiNmjueBLzE=', '9000000003');

INSERT INTO ParkingLocations (LocationName, Address, City, HourlyRate) VALUES
    (N'Phoenix Marketcity Parking', N'Whitefield Main Road, Mahadevapura', N'Bengaluru', 40),
    (N'Orion Mall Parking',         N'Dr Rajkumar Road, Rajajinagar',      N'Bengaluru', 50),
    (N'Manyata Tech Park Parking',  N'Nagavara, Outer Ring Road',          N'Bengaluru', 30),
    (N'Inorbit Mall Parking',       N'Hitec City Road, Madhapur',          N'Hyderabad', 35);

INSERT INTO ParkingSlots (LocationId, SlotNumber, SlotType)
SELECT l.LocationId, v.SlotNumber, v.SlotType
FROM ParkingLocations l
CROSS JOIN (VALUES ('A101','Car'),('A102','Car'),('A103','Car'),('A104','Car'),('A105','Car'),
                   ('B101','Bike'),('B102','Bike'),('B103','Bike'),
                   ('E101','EV'),('E102','EV')) v(SlotNumber, SlotType);

INSERT INTO Vehicles (UserId, VehicleNumber, VehicleType)
SELECT UserId, 'KA01AB1234', 'Car' FROM Users WHERE Email = 'customer@parkwise.com';
GO
