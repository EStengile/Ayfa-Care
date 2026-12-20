/*
    Demo data for AyfaCare. Run after 01_schema.sql.

    Demo sign-ins (all fictional):
      Patient : lerato.khumalo@example.com   / Demo@1234
      Doctor  : naledi.mokoena@example.com   / Demo@1234   (any doctor below uses the same password)
      Manager : admin                        / Admin@1234

    Time slots are created relative to today, so there is always something to book.
*/
-- Required for the filtered unique index on Appointments (older sqlcmd turns these off by default).
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE AyfaCare;
GO

DECLARE @demo  NVARCHAR(200) = N'100000.bfPA8rdqNT6zWL2zJ3WNng==.E4VB/GRz0p6VjJ1azvKbNpGFewK0X9txUOAy0hn8v48=';
DECLARE @admin NVARCHAR(200) = N'100000.Q6JdiN0Vs5AjIIg9vKDQGg==.Q1xkq53lcfBz03tYCmsm8PTED69GRqmyNoZuFkuBz1g=';

INSERT INTO dbo.Admins (Username, PasswordHash) VALUES (N'admin', @admin);

INSERT INTO dbo.Doctors (FullName, Email, PasswordHash, Phone, Address, LicenceNumber, Specialisation, Hospital)
VALUES
 (N'Naledi Mokoena',   N'naledi.mokoena@example.com',   @demo, N'0111234567', N'12 Vilakazi St, Orlando West, Soweto', N'MP0123456', N'General Practitioner',  N'Orlando Family Practice'),
 (N'Sipho Dlamini',    N'sipho.dlamini@example.com',    @demo, N'0219876543', N'45 Main Rd, Observatory, Cape Town',   N'DP0234567', N'Dentist',               N'Observatory Dental Studio'),
 (N'Ayesha Patel',     N'ayesha.patel@example.com',     @demo, N'0313456789', N'8 Musgrave Rd, Berea, Durban',         N'MP0345678', N'Gynaecologist',         N'Berea Women''s Health'),
 (N'Thabo Nkosi',      N'thabo.nkosi@example.com',      @demo, N'0124567890', N'230 Lynnwood Rd, Pretoria',            N'MP0456789', N'Vitality Health Check', N'Lynnwood Wellness Centre'),
 (N'Zanele Mthembu',   N'zanele.mthembu@example.com',   @demo, N'0415678901', N'17 Cape Rd, Mill Park, Gqeberha',      N'MP0567890', N'Virtual Consult',       N'AyfaCare Online'),
 (N'Pieter van Wyk',   N'pieter.vanwyk@example.com',    @demo, N'0516789012', N'3 Park Rd, Willows, Bloemfontein',     N'PR0678901', N'Clinic',                N'Willows Community Clinic');

INSERT INTO dbo.Patients (FullName, Email, PasswordHash, Phone, DateOfBirth, Gender, Address)
VALUES
 (N'Lerato Khumalo', N'lerato.khumalo@example.com', @demo, N'0821234567', '1998-03-14', N'Female', N'5 Mooi St, Braamfontein, Johannesburg'),
 (N'Kagiso Molefe',  N'kagiso.molefe@example.com',  @demo, N'0739876543', '1990-11-02', N'Male',   N'22 Long St, Cape Town');

-- Four one-hour slots per doctor for each of the next five weekdays.
DECLARE @today DATE = CAST(GETDATE() AS DATE);

;WITH Days AS
(
    SELECT TOP (10) DATEADD(DAY, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)), @today) AS SlotDate
    FROM sys.objects
),
WeekDays AS
(
    SELECT TOP (5) SlotDate FROM Days
    WHERE DATEPART(WEEKDAY, SlotDate) NOT IN (DATEPART(WEEKDAY, '2023-01-07'), DATEPART(WEEKDAY, '2023-01-08')) -- skip Sat/Sun
    ORDER BY SlotDate
),
Hours AS
(
    SELECT CAST(v.StartTime AS TIME(0)) AS StartTime FROM (VALUES ('08:00'), ('09:00'), ('11:00'), ('14:00')) v(StartTime)
)
INSERT INTO dbo.TimeSlots (DoctorId, SlotDate, StartTime, EndTime, Status)
SELECT d.DoctorId, w.SlotDate, h.StartTime, DATEADD(HOUR, 1, h.StartTime), N'Available'
FROM dbo.Doctors d CROSS JOIN WeekDays w CROSS JOIN Hours h;

-- A couple of example bookings so the dashboards are not empty.
DECLARE @slot1 INT = (SELECT TOP 1 SlotId FROM dbo.TimeSlots WHERE DoctorId = 1 ORDER BY SlotDate, StartTime);
DECLARE @slot2 INT = (SELECT TOP 1 SlotId FROM dbo.TimeSlots WHERE DoctorId = 2 ORDER BY SlotDate, StartTime);

UPDATE dbo.TimeSlots SET Status = N'Booked' WHERE SlotId IN (@slot1, @slot2);

INSERT INTO dbo.Appointments (SlotId, PatientId, Reason, Status)
VALUES
 (@slot1, 1, N'Persistent cough and mild fever for three days.', N'Pending'),
 (@slot2, 2, N'Routine check-up and cleaning.',                  N'Accepted');
GO
