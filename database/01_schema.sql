/*
    AyfaCare database schema (SQL Server 2016+ / LocalDB)

    Run this script first, then 02_seed.sql for demo data.
    It is safe to re-run: it drops and recreates the AyfaCare database.
*/
-- Required for the filtered unique index on Appointments (older sqlcmd turns these off by default).
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE master;
GO

IF DB_ID(N'AyfaCare') IS NOT NULL
BEGIN
    ALTER DATABASE AyfaCare SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AyfaCare;
END
GO

CREATE DATABASE AyfaCare;
GO

-- LocalDB turns AUTO_CLOSE on for new databases; keep the database open between requests.
ALTER DATABASE AyfaCare SET AUTO_CLOSE OFF;
GO

USE AyfaCare;
GO

CREATE TABLE dbo.Patients
(
    PatientId     INT IDENTITY(1,1) CONSTRAINT PK_Patients PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(256) NOT NULL CONSTRAINT UQ_Patients_Email UNIQUE,
    PasswordHash  NVARCHAR(200) NOT NULL,
    Phone         NVARCHAR(20)  NULL,
    DateOfBirth   DATE          NULL,
    Gender        NVARCHAR(20)  NULL,
    Address       NVARCHAR(250) NULL,
    CreatedAt     DATETIME2(0)  NOT NULL CONSTRAINT DF_Patients_CreatedAt DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Doctors
(
    DoctorId       INT IDENTITY(1,1) CONSTRAINT PK_Doctors PRIMARY KEY,
    FullName       NVARCHAR(100) NOT NULL,
    Email          NVARCHAR(256) NOT NULL CONSTRAINT UQ_Doctors_Email UNIQUE,
    PasswordHash   NVARCHAR(200) NOT NULL,
    Phone          NVARCHAR(20)  NULL,
    Address        NVARCHAR(250) NULL,
    LicenceNumber  NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Doctors_Licence UNIQUE,
    Specialisation NVARCHAR(50)  NOT NULL,
    Hospital       NVARCHAR(150) NULL,
    PhotoPath      NVARCHAR(260) NULL,
    CreatedAt      DATETIME2(0)  NOT NULL CONSTRAINT DF_Doctors_CreatedAt DEFAULT SYSDATETIME()
);
GO

CREATE INDEX IX_Doctors_Specialisation ON dbo.Doctors (Specialisation);
GO

CREATE TABLE dbo.TimeSlots
(
    SlotId    INT IDENTITY(1,1) CONSTRAINT PK_TimeSlots PRIMARY KEY,
    DoctorId  INT          NOT NULL CONSTRAINT FK_TimeSlots_Doctors REFERENCES dbo.Doctors (DoctorId) ON DELETE CASCADE,
    SlotDate  DATE         NOT NULL,
    StartTime TIME(0)      NOT NULL,
    EndTime   TIME(0)      NOT NULL,
    Status    NVARCHAR(20) NOT NULL CONSTRAINT DF_TimeSlots_Status DEFAULT N'Available',
    CONSTRAINT CK_TimeSlots_Times  CHECK (EndTime > StartTime),
    CONSTRAINT CK_TimeSlots_Status CHECK (Status IN (N'Available', N'Booked', N'Unavailable'))
);
GO

CREATE INDEX IX_TimeSlots_Doctor_Date ON dbo.TimeSlots (DoctorId, SlotDate, StartTime);
GO

CREATE TABLE dbo.Appointments
(
    AppointmentId INT IDENTITY(1,1) CONSTRAINT PK_Appointments PRIMARY KEY,
    SlotId        INT           NOT NULL CONSTRAINT FK_Appointments_TimeSlots REFERENCES dbo.TimeSlots (SlotId),
    PatientId     INT           NOT NULL CONSTRAINT FK_Appointments_Patients  REFERENCES dbo.Patients (PatientId),
    Reason        NVARCHAR(500) NOT NULL,
    BookedAt      DATETIME2(0)  NOT NULL CONSTRAINT DF_Appointments_BookedAt DEFAULT SYSDATETIME(),
    UpdatedAt     DATETIME2(0)  NOT NULL CONSTRAINT DF_Appointments_UpdatedAt DEFAULT SYSDATETIME(),
    Status        NVARCHAR(20)  NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT N'Pending',
    CONSTRAINT CK_Appointments_Status CHECK (Status IN (N'Pending', N'Accepted', N'Declined', N'Cancelled'))
);
GO

-- A slot can have many past (declined/cancelled) appointments but only one open one.
CREATE UNIQUE INDEX UX_Appointments_OpenSlot
    ON dbo.Appointments (SlotId)
    WHERE Status IN (N'Pending', N'Accepted');
GO

CREATE INDEX IX_Appointments_Patient ON dbo.Appointments (PatientId);
GO

CREATE TABLE dbo.Admins
(
    AdminId      INT IDENTITY(1,1) CONSTRAINT PK_Admins PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Admins_Username UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL
);
GO
