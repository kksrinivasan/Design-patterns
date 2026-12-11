USE [master];
GO

IF DB_ID(N'RailwaysReservationSystem') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [RailwaysReservationSystem]');
END;
GO

USE [RailwaysReservationSystem];
GO

IF OBJECT_ID(N'dbo.StationMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StationMaster
    (
        StationId int NOT NULL CONSTRAINT PK_StationMaster PRIMARY KEY,
        StationName varchar(50) NOT NULL,
        StationNumber varchar(50) NOT NULL,
        StationLocation varchar(50) NOT NULL,
        StationIdDet xml NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.TrainMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TrainMaster
    (
        TrainId int NOT NULL CONSTRAINT PK_TrainMaster PRIMARY KEY,
        TrainNumber varchar(50) NOT NULL,
        TrainName varchar(max) NOT NULL,
        SourceStation varchar(max) NOT NULL,
        DestinationStation varchar(max) NOT NULL,
        TrainIdDet xml NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.PassengerMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PassengerMaster
    (
        PassengerId int NOT NULL CONSTRAINT PK_PassengerMaster PRIMARY KEY,
        PassengerName varchar(max) NOT NULL,
        Age int NOT NULL,
        Address varchar(max) NOT NULL,
        PassengerIdDet xml NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.TrainStationRelation', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TrainStationRelation
    (
        TrainId int NOT NULL,
        StationId int NOT NULL,
        TrainName varchar(50) NOT NULL,
        StationName varchar(50) NOT NULL,
        StationNumber varchar(50) NOT NULL,
        StationLocation varchar(50) NOT NULL,
        TrainStationIdDet xml NOT NULL,
        CONSTRAINT PK_TrainStationRelation PRIMARY KEY (TrainId, StationId)
    );
END;
GO

IF OBJECT_ID(N'dbo.TrainScheduleMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TrainScheduleMaster
    (
        TrainName varchar(50) NOT NULL,
        StationName varchar(50) NOT NULL,
        DayOfArrival varchar(max) NOT NULL,
        DayOfDeparture varchar(max) NOT NULL,
        ArrivalTime time(7) NOT NULL,
        DepartureTime time(7) NOT NULL,
        TrainScheduleIdDet xml NOT NULL,
        TrainId int NOT NULL,
        StationId int NOT NULL,
        CONSTRAINT PK_TrainScheduleMaster PRIMARY KEY (TrainId, StationId)
    );
END;
GO

IF OBJECT_ID(N'dbo.TrainBookingInfo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TrainBookingInfo
    (
        TrainId int NOT NULL,
        BookingId varchar(50) NOT NULL,
        TrainName varchar(50) NOT NULL,
        BoardingStationName varchar(max) NULL,
        DestinationStationName varchar(max) NOT NULL,
        UserId int NOT NULL,
        UserName varchar(50) NOT NULL,
        BookingStatus varchar(50) NOT NULL,
        DateOfJourney date NOT NULL,
        BookingDate date NOT NULL,
        TotalBookedAmount money NOT NULL,
        TrainIdBookingIdDetXML xml NOT NULL,
        CONSTRAINT PK_TrainBookingInfo PRIMARY KEY (TrainId, BookingId)
    );
END;
GO

IF OBJECT_ID(N'dbo.SeatMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SeatMaster
    (
        AvailableStatus varchar(max) NOT NULL,
        PassengerId int NOT NULL,
        PassengerName varchar(50) NOT NULL,
        SeatNumber varchar(50) NOT NULL,
        ClassType varchar(50) NOT NULL,
        PerSeatBookingAmount money NOT NULL,
        BookingId varchar(255) NOT NULL,
        SeatMasterIdDet xml NOT NULL,
        TotalBookedAmount money NOT NULL CONSTRAINT DF_SeatMaster_TotalBookedAmount DEFAULT 0,
        TrainId int NULL,
        CONSTRAINT PK_SeatMaster PRIMARY KEY (SeatNumber, BookingId)
    );
END;
GO

-- Allocate a booking number once, including while its form is still open.
-- Old booking labels stay intact and existing numeric B labels set the starting point.
IF OBJECT_ID(N'dbo.RailwayBookingNumber', N'SO') IS NULL
BEGIN
    DECLARE @NextBookingNumber bigint;
    SELECT @NextBookingNumber = COALESCE(MAX(TRY_CONVERT(bigint, SUBSTRING(BookingId, 2, 255))), 0) + 1
    FROM (
        SELECT BookingId FROM dbo.TrainBookingInfo
        UNION ALL
        SELECT BookingId FROM dbo.SeatMaster
    ) AS ExistingBooking
    WHERE BookingId LIKE 'B[0-9]%' AND SUBSTRING(BookingId, 2, 255) NOT LIKE '%[^0-9]%';

    DECLARE @CreateBookingSequence nvarchar(300) = N'CREATE SEQUENCE dbo.RailwayBookingNumber AS bigint START WITH '
        + CONVERT(nvarchar(20), @NextBookingNumber) + N' INCREMENT BY 1;';
    EXEC sys.sp_executesql @CreateBookingSequence;
END;
GO

-- Preserve historical seat identifiers on existing installations. New saves use SeatNumber.
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID(N'dbo.SeatMaster') AND name = N'SeatId' AND is_nullable = 0)
    ALTER TABLE dbo.SeatMaster ALTER COLUMN SeatId int NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.StationMaster WHERE StationId = 1)
    INSERT dbo.StationMaster VALUES (1, 'Dublin Central', 'DUB-001', 'Dublin', N'<Station><Id>1</Id></Station>');
IF NOT EXISTS (SELECT 1 FROM dbo.StationMaster WHERE StationId = 2)
    INSERT dbo.StationMaster VALUES (2, 'Cork Central', 'CRK-001', 'Cork', N'<Station><Id>2</Id></Station>');

IF NOT EXISTS (SELECT 1 FROM dbo.TrainMaster WHERE TrainId = 1)
    INSERT dbo.TrainMaster VALUES (1, 'DP-100', 'Companion Express', 'Dublin Central', 'Cork Central', N'<Train><Id>1</Id></Train>');

IF NOT EXISTS (SELECT 1 FROM dbo.PassengerMaster WHERE PassengerId = 1)
    INSERT dbo.PassengerMaster VALUES (1, 'Sam Rowan', 30, 'Fictional sample address', N'<Passenger><Id>1</Id></Passenger>');

IF NOT EXISTS (SELECT 1 FROM dbo.TrainStationRelation WHERE TrainId = 1 AND StationId = 1)
    INSERT dbo.TrainStationRelation VALUES (1, 1, 'Companion Express', 'Dublin Central', 'DUB-001', 'Dublin', N'<Relation><TrainId>1</TrainId><StationId>1</StationId></Relation>');
IF NOT EXISTS (SELECT 1 FROM dbo.TrainStationRelation WHERE TrainId = 1 AND StationId = 2)
    INSERT dbo.TrainStationRelation VALUES (1, 2, 'Companion Express', 'Cork Central', 'CRK-001', 'Cork', N'<Relation><TrainId>1</TrainId><StationId>2</StationId></Relation>');

IF NOT EXISTS (SELECT 1 FROM dbo.TrainScheduleMaster WHERE TrainId = 1 AND StationId = 1)
    INSERT dbo.TrainScheduleMaster VALUES ('Companion Express', 'Dublin Central', 'Monday', 'Monday', '09:00', '09:10', N'<Schedule><Stop>1</Stop></Schedule>', 1, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TrainScheduleMaster WHERE TrainId = 1 AND StationId = 2)
    INSERT dbo.TrainScheduleMaster VALUES ('Companion Express', 'Cork Central', 'Monday', 'Monday', '11:30', '11:40', N'<Schedule><Stop>2</Stop></Schedule>', 1, 2);

IF NOT EXISTS (SELECT 1 FROM dbo.TrainBookingInfo WHERE TrainId = 1 AND BookingId = 'BOOK-001')
    INSERT dbo.TrainBookingInfo VALUES (1, 'BOOK-001', 'Companion Express', 'Dublin Central', 'Cork Central', 1, 'Sam Rowan', 'Confirmed', DATEADD(day, 7, CAST(GETDATE() AS date)), CAST(GETDATE() AS date), 35.00, N'<Booking><Id>BOOK-001</Id></Booking>');

IF NOT EXISTS (SELECT 1 FROM dbo.SeatMaster WHERE SeatNumber = 'A1' AND BookingId = 'BOOK-001')
    INSERT dbo.SeatMaster
        (AvailableStatus, PassengerId, PassengerName, SeatNumber, ClassType, PerSeatBookingAmount,
         BookingId, SeatMasterIdDet, TotalBookedAmount, TrainId)
    VALUES ('Booked', 1, 'Sam Rowan', 'A1', 'Standard', 35.00, 'BOOK-001', N'<Seat><Number>A1</Number></Seat>', 35.00, 1);
GO

-- Older companion installs used abbreviated XML in these example rows.
-- Replace those placeholders from the row's current values, leaving user-authored XML alone.
UPDATE s
SET TrainScheduleIdDet =
    (SELECT s.TrainId AS TrainID, s.TrainName,
        (SELECT s.StationId, s.StationName,
            (SELECT s.TrainId, s.StationId, s.TrainName, s.StationName,
                    s.DayOfArrival, s.DayOfDeparture, s.ArrivalTime, s.DepartureTime
             FOR XML PATH('ScheduleMaster'), TYPE) AS objSchedule
         FOR XML PATH('StationMaster'), TYPE) AS objStation
     FOR XML PATH('TrainMaster'), TYPE)
FROM dbo.TrainScheduleMaster s
WHERE s.TrainId = 1 AND s.StationId IN (1, 2)
  AND CONVERT(nvarchar(max), s.TrainScheduleIdDet) IN
      (N'<Schedule><Stop>1</Stop></Schedule>', N'<Schedule><Stop>2</Stop></Schedule>');

UPDATE b
SET TrainIdBookingIdDetXML =
    (SELECT b.TrainId AS TrainID, b.TrainName,
        (SELECT COALESCE(st.StationId, 0) AS StationId, b.BoardingStationName AS StationName,
            (SELECT b.TrainId, COALESCE(st.StationId, 0) AS StationId, b.TrainName,
                    b.BoardingStationName AS StationName,
                (SELECT b.TrainId, b.TrainName, b.BookingId, b.BoardingStationName, b.DestinationStationName,
                        b.UserName, b.BookingStatus, CONVERT(char(10), b.DateOfJourney, 23) AS DateOfJourney,
                        CONVERT(char(10), b.BookingDate, 23) AS BookingDate, b.TotalBookedAmount
                 FOR XML PATH('BookingMaster'), TYPE) AS objBooking
             FOR XML PATH('ScheduleMaster'), TYPE) AS objSchedule
         FOR XML PATH('StationMaster'), TYPE) AS objStation
     FOR XML PATH('TrainMaster'), TYPE)
FROM dbo.TrainBookingInfo b
OUTER APPLY (SELECT MIN(StationId) AS StationId FROM dbo.StationMaster WHERE StationName = b.BoardingStationName) st
WHERE b.TrainId = 1 AND b.BookingId = 'BOOK-001'
  AND CONVERT(nvarchar(max), b.TrainIdBookingIdDetXML) = N'<Booking><Id>BOOK-001</Id></Booking>';

UPDATE s
SET SeatMasterIdDet =
    (SELECT b.TrainId AS TrainID, b.TrainName,
        (SELECT COALESCE(st.StationId, 0) AS StationId, b.BoardingStationName AS StationName,
            (SELECT b.TrainId, COALESCE(st.StationId, 0) AS StationId, b.TrainName,
                    b.BoardingStationName AS StationName,
                (SELECT b.TrainId, b.TrainName, b.BookingId, b.BoardingStationName, b.DestinationStationName,
                        b.UserName, b.BookingStatus, CONVERT(char(10), b.DateOfJourney, 23) AS DateOfJourney,
                        CONVERT(char(10), b.BookingDate, 23) AS BookingDate, b.TotalBookedAmount,
                    (SELECT s.TrainId, s.SeatNumber, s.ClassType, s.AvailableStatus AS AvailabilityStatus,
                            s.PerSeatBookingAmount AS PerSeatBookedAmount, s.TotalBookedAmount,
                        (SELECT s.PassengerId, s.PassengerName, COALESCE(p.Age, 0) AS Age,
                                COALESCE(p.Address, '') AS Address
                         FOR XML PATH('PassengerMaster'), TYPE) AS objPassenger
                     FOR XML PATH('SeatMaster'), TYPE) AS objSeat
                 FOR XML PATH('BookingMaster'), TYPE) AS objBooking
             FOR XML PATH('ScheduleMaster'), TYPE) AS objSchedule
         FOR XML PATH('StationMaster'), TYPE) AS objStation
     FOR XML PATH('TrainMaster'), TYPE)
FROM dbo.SeatMaster s
JOIN dbo.TrainBookingInfo b ON b.TrainId = s.TrainId AND b.BookingId = s.BookingId
LEFT JOIN dbo.PassengerMaster p ON p.PassengerId = s.PassengerId
OUTER APPLY (SELECT MIN(StationId) AS StationId FROM dbo.StationMaster WHERE StationName = b.BoardingStationName) st
WHERE s.TrainId = 1 AND s.BookingId = 'BOOK-001' AND s.SeatNumber = 'A1'
  AND CONVERT(nvarchar(max), s.SeatMasterIdDet) = N'<Seat><Number>A1</Number></Seat>';
GO

PRINT 'RailwaysReservationSystem is ready.';
GO
