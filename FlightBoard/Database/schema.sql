IF DB_ID('FlightBoard') IS NULL
    CREATE DATABASE FlightBoard;
GO

USE FlightBoard;
GO

DROP TABLE IF EXISTS dbo.Flights;
GO

CREATE TABLE dbo.Flights (
    FlightId      INT IDENTITY(1,1) PRIMARY KEY,
    FlightNumber  NVARCHAR(10) NOT NULL,
    Origin        NCHAR(3)     NOT NULL,
    Destination   NCHAR(3)     NOT NULL,
    DepartureTime DATETIME2    NOT NULL,
    Status        NVARCHAR(20) NOT NULL,
    Gate          NVARCHAR(5)  NULL,
    Aircraft      NVARCHAR(30) NULL
);
GO

INSERT INTO dbo.Flights (FlightNumber, Origin, Destination, DepartureTime, Status, Gate, Aircraft) VALUES
('FB101', 'SGU', 'SLC', '2026-12-01 06:30', 'On Time',   'A1', 'E175'),
('FB102', 'SLC', 'SGU', '2026-12-01 08:15', 'On Time',   'B4', 'E175'),
('FB205', 'SLC', 'DEN', '2026-12-01 07:00', 'Boarding',  'B2', 'CRJ700'),
('FB318', 'SGU', 'PHX', '2026-12-01 09:45', 'Delayed',   'A3', 'CRJ700'),
('FB422', 'LAX', 'SLC', '2026-12-01 10:20', 'On Time',   'C7', 'E175'),
('FB530', 'SEA', 'SLC', '2026-12-01 11:05', 'Departed',  'D2', 'E175'),
('FB611', 'SLC', 'LAS', '2026-12-01 12:40', 'On Time',   'B6', 'CRJ900'),
('FB707', 'DEN', 'SGU', '2026-12-01 13:30', 'Delayed',   'C1', 'CRJ700'),
('FB814', 'PHX', 'SLC', '2026-12-01 14:10', 'Cancelled', NULL, 'CRJ900'),
('FB920', 'SGU', 'LAX', '2026-12-01 15:55', 'On Time',   'A2', 'E175');
GO

CREATE OR ALTER PROCEDURE dbo.GetFlights
AS
BEGIN
    SET NOCOUNT ON;
    SELECT FlightId, FlightNumber, Origin, Destination, DepartureTime, Status
    FROM dbo.Flights
    ORDER BY DepartureTime;
END
GO

CREATE OR ALTER PROCEDURE dbo.GetFlightById
    @FlightId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT FlightId, FlightNumber, Origin, Destination, DepartureTime, Status, Gate, Aircraft
    FROM dbo.Flights
    WHERE FlightId = @FlightId;
END
GO

CREATE OR ALTER PROCEDURE dbo.InsertFlight
    @FlightNumber  NVARCHAR(10),
    @Origin        NCHAR(3),
    @Destination   NCHAR(3),
    @DepartureTime DATETIME2,
    @Status        NVARCHAR(20),
    @Gate          NVARCHAR(5)  = NULL,
    @Aircraft      NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Flights (FlightNumber, Origin, Destination, DepartureTime, Status, Gate, Aircraft)
    VALUES (@FlightNumber, @Origin, @Destination, @DepartureTime, @Status, @Gate, @Aircraft);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS FlightId;
END
GO

CREATE OR ALTER PROCEDURE dbo.DeleteFlight
    @FlightId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Flights WHERE FlightId = @FlightId;

    SELECT @@ROWCOUNT AS RowsDeleted;
END
GO