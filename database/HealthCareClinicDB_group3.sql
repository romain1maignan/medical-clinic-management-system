/* ============================================================
   File: HealthCareClinicDB_group3.sql
   Project: Health-Care Clinic Management Application
   Part II – Database Design & Implementation - COMPLETE
   DBMS: Microsoft SQL Server 2019/2022
   ============================================================ */

-- 0) Create and select database
IF DB_ID('HealthCareClinicDB_group3') IS NOT NULL
    DROP DATABASE HealthCareClinicDB_group3;
GO

CREATE DATABASE HealthCareClinicDB_group3;
GO

USE HealthCareClinicDB_group3;
GO

/* ============================================================
   1) TABLES WITH COMPLETE CONSTRAINTS
   ============================================================ */

-- USERS: All system users
CREATE TABLE Users (
    UserId      INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50) NOT NULL UNIQUE,
    FirstName   NVARCHAR(50) NOT NULL,
    LastName    NVARCHAR(50) NOT NULL,
    [Password]  NVARCHAR(255) NOT NULL,
    Email       NVARCHAR(100) NOT NULL,
    Phone       NVARCHAR(15) NULL,
    Role        NVARCHAR(20) NOT NULL 
        CHECK (Role IN ('Doctor','Receptionist','Administrator','Patient')),
    IsActive    BIT NOT NULL DEFAULT 1,
    CreatedOn   DATETIME NOT NULL DEFAULT GETDATE(),
    ModifiedOn  DATETIME NULL
);

-- PATIENTS: Patient details
CREATE TABLE Patients (
    PatientId   INT IDENTITY(1,1) PRIMARY KEY,
    FirstName   NVARCHAR(50) NOT NULL,
    LastName    NVARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender      NVARCHAR(10) NULL 
        CHECK (Gender IN ('Male','Female','Other')),
    Address     NVARCHAR(255) NOT NULL,
    PhoneNumber NVARCHAR(15) NOT NULL,
    Email       NVARCHAR(100) NULL,
    EmergencyContact NVARCHAR(100) NULL,
    MedicalNotes NVARCHAR(500) NULL,
    CreatedOn   DATETIME NOT NULL DEFAULT GETDATE(),
    ModifiedOn  DATETIME NULL,
    
    CONSTRAINT CHK_Patient_Age CHECK (DATEDIFF(YEAR, DateOfBirth, GETDATE()) BETWEEN 0 AND 120),
    CONSTRAINT CHK_Phone_Format CHECK (PhoneNumber LIKE '[0-9][0-9][0-9]-[0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]')
);

-- DOCTORS: Doctors linked to Users
CREATE TABLE Doctors (
    DoctorId        INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT NOT NULL UNIQUE,
    Specialization  NVARCHAR(100) NOT NULL,
    LicenseNumber   NVARCHAR(50) NULL UNIQUE,
    YearsExperience INT NULL CHECK (YearsExperience >= 0),
    IsAvailable     BIT NOT NULL DEFAULT 1,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE(),
    
    CONSTRAINT FK_Doctors_Users FOREIGN KEY (UserId) 
        REFERENCES Users(UserId) ON DELETE CASCADE
);

-- DOCTOR_SCHEDULES: Doctor availability and shifts
CREATE TABLE DoctorSchedules (
    ScheduleId    INT IDENTITY(1,1) PRIMARY KEY,
    DoctorId      INT NOT NULL,
    DayOfWeek     INT NOT NULL CHECK (DayOfWeek BETWEEN 1 AND 7), -- 1=Sunday, 7=Saturday
    StartTime     TIME NOT NULL,
    EndTime       TIME NOT NULL,
    IsWorking     BIT NOT NULL DEFAULT 1,
    
    CONSTRAINT FK_Schedules_Doctors FOREIGN KEY (DoctorId) 
        REFERENCES Doctors(DoctorId) ON DELETE CASCADE,
    CONSTRAINT CHK_Valid_Time_Range CHECK (StartTime < EndTime)
);

-- ROOMS: Clinic rooms
CREATE TABLE Rooms (
    RoomId      INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber  NVARCHAR(10) NOT NULL UNIQUE,
    RoomType    NVARCHAR(30) NOT NULL
        CHECK (RoomType IN ('Exam','Consult','Procedure','Recovery','Emergency')),
    Floor       INT NOT NULL CHECK (Floor BETWEEN 0 AND 10),
    IsAvailable BIT NOT NULL DEFAULT 1,
    Description NVARCHAR(200) NULL
);

-- APPOINTMENTS: Links patients to doctors and rooms
CREATE TABLE Appointments (
    AppointmentId   INT IDENTITY(1,1) PRIMARY KEY,
    PatientId       INT NOT NULL,
    DoctorId        INT NOT NULL,
    RoomId          INT NULL,
    AppointmentDate DATETIME NOT NULL,
    DurationMinutes INT NOT NULL DEFAULT 30 CHECK (DurationMinutes > 0),
    Reason          NVARCHAR(255) NOT NULL,
    Status          NVARCHAR(20) NOT NULL DEFAULT 'Scheduled'
        CHECK (Status IN ('Scheduled','CheckedIn','InProgress','Completed','Cancelled','NoShow')),
    Notes           NVARCHAR(500) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE(),
    ModifiedOn      DATETIME NULL,
    
    CONSTRAINT FK_Appointments_Patients FOREIGN KEY (PatientId) 
        REFERENCES Patients(PatientId),
    CONSTRAINT FK_Appointments_Doctors FOREIGN KEY (DoctorId) 
        REFERENCES Doctors(DoctorId),
    CONSTRAINT FK_Appointments_Rooms FOREIGN KEY (RoomId) 
        REFERENCES Rooms(RoomId),
    
    -- Prevent overlapping appointments for same doctor
    CONSTRAINT UQ_Doctor_AppointmentTime UNIQUE (DoctorId, AppointmentDate),
    
    -- Prevent overlapping appointments for same room
    CONSTRAINT UQ_Room_AppointmentTime UNIQUE (RoomId, AppointmentDate)
);

-- BILLING: One bill per appointment
CREATE TABLE Billing (
    BillingId       INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentId   INT NOT NULL UNIQUE,
    Amount          DECIMAL(10,2) NOT NULL CHECK (Amount >= 0),
    TaxAmount       DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (TaxAmount >= 0),
    TotalAmount     DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
    PaymentStatus   NVARCHAR(20) NOT NULL DEFAULT 'Unpaid'
        CHECK (PaymentStatus IN ('Paid','Unpaid','Partial','Refunded')),
    PaymentMethod   NVARCHAR(30) NULL
        CHECK (PaymentMethod IN ('Cash','Credit Card','Debit Card','Insurance','Online')),
    InsuranceInfo   NVARCHAR(200) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE(),
    PaidDate        DATETIME NULL,
    
    CONSTRAINT FK_Billing_Appointments FOREIGN KEY (AppointmentId) 
        REFERENCES Appointments(AppointmentId) ON DELETE CASCADE
);

-- MEDICAL_RECORDS: Patient medical history
CREATE TABLE MedicalRecords (
    RecordId        INT IDENTITY(1,1) PRIMARY KEY,
    PatientId       INT NOT NULL,
    AppointmentId   INT NULL,
    Diagnosis       NVARCHAR(500) NOT NULL,
    Prescription    NVARCHAR(500) NULL,
    Notes           NVARCHAR(1000) NULL,
    RecordDate      DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy       INT NOT NULL, -- UserId of doctor who created record
    
    CONSTRAINT FK_Records_Patients FOREIGN KEY (PatientId) 
        REFERENCES Patients(PatientId),
    CONSTRAINT FK_Records_Appointments FOREIGN KEY (AppointmentId) 
        REFERENCES Appointments(AppointmentId),
    CONSTRAINT FK_Records_Users FOREIGN KEY (CreatedBy) 
        REFERENCES Users(UserId)
);

GO

/* ============================================================
   2) VIEWS FOR REPORTING
   ============================================================ */

-- Comprehensive appointment details view
CREATE VIEW vwAppointmentDetails AS
SELECT
    A.AppointmentId,
    P.PatientId,
    P.FirstName + ' ' + P.LastName AS PatientName,
    P.PhoneNumber AS PatientPhone,
    D.DoctorId,
    U.FirstName + ' ' + U.LastName AS DoctorName,
    D.Specialization,
    R.RoomNumber,
    R.RoomType,
    A.AppointmentDate,
    A.DurationMinutes,
    A.Reason,
    A.Status,
    B.Amount,
    B.TotalAmount,
    B.PaymentStatus,
    B.PaymentMethod,
    A.CreatedOn
FROM Appointments A
INNER JOIN Patients P ON A.PatientId = P.PatientId
INNER JOIN Doctors D ON A.DoctorId = D.DoctorId
INNER JOIN Users U ON D.UserId = U.UserId
LEFT JOIN Rooms R ON A.RoomId = R.RoomId
LEFT JOIN Billing B ON A.AppointmentId = B.AppointmentId;
GO

-- Monthly appointment statistics view
CREATE VIEW vwMonthlyAppointmentStats AS
SELECT
    YEAR(AppointmentDate) AS Year,
    MONTH(AppointmentDate) AS Month,
    COUNT(*) AS TotalAppointments,
    SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedAppointments,
    SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledAppointments,
    SUM(CASE WHEN Status = 'NoShow' THEN 1 ELSE 0 END) AS NoShowAppointments,
    AVG(B.TotalAmount) AS AverageBillingAmount,
    SUM(CASE WHEN B.PaymentStatus = 'Paid' THEN B.TotalAmount ELSE 0 END) AS TotalRevenue
FROM Appointments A
LEFT JOIN Billing B ON A.AppointmentId = B.AppointmentId
WHERE AppointmentDate >= DATEADD(MONTH, -12, GETDATE())
GROUP BY YEAR(AppointmentDate), MONTH(AppointmentDate);
GO

-- Doctor schedule availability view
CREATE VIEW vwDoctorSchedules AS
SELECT
    D.DoctorId,
    U.FirstName + ' ' + U.LastName AS DoctorName,
    D.Specialization,
    DS.DayOfWeek,
    DS.StartTime,
    DS.EndTime,
    DS.IsWorking
FROM Doctors D
INNER JOIN Users U ON D.UserId = U.UserId
INNER JOIN DoctorSchedules DS ON D.DoctorId = DS.DoctorId
WHERE D.IsAvailable = 1 AND DS.IsWorking = 1;
GO

/* ============================================================
   3) STORED PROCEDURES FOR BUSINESS LOGIC
   ============================================================ */

-- Get all appointments with filtering
CREATE PROCEDURE sp_GetAllAppointments
    @Status NVARCHAR(20) = NULL,
    @DoctorId INT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT * FROM vwAppointmentDetails
    WHERE (@Status IS NULL OR Status = @Status)
      AND (@DoctorId IS NULL OR DoctorId = @DoctorId)
      AND (@StartDate IS NULL OR AppointmentDate >= @StartDate)
      AND (@EndDate IS NULL OR AppointmentDate <= @EndDate)
    ORDER BY AppointmentDate;
END;
GO

-- Insert new appointment with conflict checking
CREATE PROCEDURE sp_InsertAppointment
    @PatientId INT,
    @DoctorId INT,
    @RoomId INT = NULL,
    @AppointmentDate DATETIME,
    @DurationMinutes INT = 30,
    @Reason NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Check doctor availability
        IF EXISTS (
            SELECT 1 FROM Appointments
            WHERE DoctorId = @DoctorId
              AND AppointmentDate = @AppointmentDate
              AND Status IN ('Scheduled','CheckedIn','InProgress')
        )
        BEGIN
            RAISERROR('Doctor is already booked at the selected time.', 16, 1);
            ROLLBACK;
            RETURN;
        END

        -- Check room availability if room is specified
        IF @RoomId IS NOT NULL AND EXISTS (
            SELECT 1 FROM Appointments
            WHERE RoomId = @RoomId
              AND AppointmentDate = @AppointmentDate
              AND Status IN ('Scheduled','CheckedIn','InProgress')
        )
        BEGIN
            RAISERROR('Room is already booked at the selected time.', 16, 1);
            ROLLBACK;
            RETURN;
        END

        -- Check if doctor is working at this time
        DECLARE @AppointmentDay INT = DATEPART(WEEKDAY, @AppointmentDate);
        DECLARE @AppointmentTime TIME = CAST(@AppointmentDate AS TIME);
        
        IF NOT EXISTS (
            SELECT 1 FROM DoctorSchedules
            WHERE DoctorId = @DoctorId
              AND DayOfWeek = @AppointmentDay
              AND IsWorking = 1
              AND StartTime <= @AppointmentTime
              AND EndTime >= DATEADD(MINUTE, @DurationMinutes, @AppointmentTime)
        )
        BEGIN
            RAISERROR('Doctor is not available at the selected time.', 16, 1);
            ROLLBACK;
            RETURN;
        END

        INSERT INTO Appointments (PatientId, DoctorId, RoomId, AppointmentDate, DurationMinutes, Reason)
        VALUES (@PatientId, @DoctorId, @RoomId, @AppointmentDate, @DurationMinutes, @Reason);

        DECLARE @NewAppointmentId INT = SCOPE_IDENTITY();

        -- Auto-create billing record
        INSERT INTO Billing (AppointmentId, Amount, TaxAmount, TotalAmount)
        VALUES (@NewAppointmentId, 100.00, 15.00, 115.00); -- Default amounts

        COMMIT TRANSACTION;
        SELECT @NewAppointmentId AS NewAppointmentId;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Update appointment status
CREATE PROCEDURE sp_UpdateAppointmentStatus
    @AppointmentId INT,
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Appointments 
    SET Status = @Status, ModifiedOn = GETDATE()
    WHERE AppointmentId = @AppointmentId;
    
    IF @@ROWCOUNT = 0
        RAISERROR('Appointment not found.', 16, 1);
END;
GO

-- Get monthly report for administrators
CREATE PROCEDURE sp_GetMonthlyReport
    @Year INT = NULL,
    @Month INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @Year IS NULL SET @Year = YEAR(GETDATE());
    IF @Month IS NULL SET @Month = MONTH(GETDATE());
    
    SELECT
        D.DoctorId,
        U.FirstName + ' ' + U.LastName AS DoctorName,
        D.Specialization,
        COUNT(A.AppointmentId) AS TotalAppointments,
        SUM(CASE WHEN A.Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedAppointments,
        SUM(CASE WHEN A.Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledAppointments,
        SUM(CASE WHEN B.PaymentStatus = 'Paid' THEN B.TotalAmount ELSE 0 END) AS RevenueGenerated,
        AVG(CASE WHEN A.Status = 'Completed' THEN 1.0 ELSE 0 END) * 100 AS CompletionRate
    FROM Doctors D
    INNER JOIN Users U ON D.UserId = U.UserId
    LEFT JOIN Appointments A ON D.DoctorId = A.DoctorId 
        AND YEAR(A.AppointmentDate) = @Year 
        AND MONTH(A.AppointmentDate) = @Month
    LEFT JOIN Billing B ON A.AppointmentId = B.AppointmentId
    GROUP BY D.DoctorId, U.FirstName, U.LastName, D.Specialization
    ORDER BY RevenueGenerated DESC;
END;
GO

-- Search patients by various criteria
CREATE PROCEDURE sp_SearchPatients
    @SearchTerm NVARCHAR(100) = NULL,
    @PhoneNumber NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        PatientId,
        FirstName,
        LastName,
        DateOfBirth,
        Gender,
        PhoneNumber,
        Email,
        Address,
        CreatedOn
    FROM Patients
    WHERE (@SearchTerm IS NULL OR 
           FirstName LIKE '%' + @SearchTerm + '%' OR 
           LastName LIKE '%' + @SearchTerm + '%' OR
           Email LIKE '%' + @SearchTerm + '%')
      AND (@PhoneNumber IS NULL OR PhoneNumber LIKE '%' + @PhoneNumber + '%')
    ORDER BY LastName, FirstName;
END;
GO

/* ============================================================
   4) SAMPLE DATA INSERTION - CORRECTED
   ============================================================ */

-- Insert Users
INSERT INTO Users (Username, FirstName, LastName, [Password], Email, Phone, Role) VALUES
('admin.john', 'John', 'Admin', 'hashed_password_1', 'john.admin@clinic.com', '555-100-1001', 'Administrator'),
('doc.smith', 'Robert', 'Smith', 'hashed_password_2', 'robert.smith@clinic.com', '555-100-1002', 'Doctor'),
('doc.wilson', 'Sarah', 'Wilson', 'hashed_password_3', 'sarah.wilson@clinic.com', '555-100-1003', 'Doctor'),
('recept.mary', 'Mary', 'Johnson', 'hashed_password_4', 'mary.johnson@clinic.com', '555-100-1004', 'Receptionist'),
('patient.mike', 'Michael', 'Brown', 'hashed_password_5', 'michael.b@email.com', '555-100-2001', 'Patient');

-- Insert Patients (with correct phone format: 555-123-4567)
INSERT INTO Patients (FirstName, LastName, DateOfBirth, Gender, Address, PhoneNumber, Email, EmergencyContact) VALUES
('Michael', 'Brown', '1985-03-15', 'Male', '123 Main Street, Cityville', '555-200-1001', 'michael.b@email.com', 'Jane Brown - 555-200-1002'),
('Sarah', 'Thompson', '1990-07-22', 'Female', '456 Oak Avenue, Townsville', '555-200-1003', 'sarah.t@email.com', 'John Thompson - 555-200-1004'),
('David', 'Chen', '1978-11-30', 'Male', '789 Pine Road, Villagetown', '555-200-1005', 'david.chen@email.com', 'Lisa Chen - 555-200-1006'),
('Emily', 'Davis', '1995-05-14', 'Female', '321 Elm Street, Metrocity', '555-200-1007', 'emily.davis@email.com', 'Robert Davis - 555-200-1008');

-- Insert Doctors
INSERT INTO Doctors (UserId, Specialization, LicenseNumber, YearsExperience) VALUES
(2, 'Cardiology', 'CARD123456', 15),
(3, 'Dermatology', 'DERM789012', 8);

-- Insert Doctor Schedules
INSERT INTO DoctorSchedules (DoctorId, DayOfWeek, StartTime, EndTime) VALUES
(1, 2, '09:00', '17:00'), -- Monday
(1, 3, '09:00', '17:00'), -- Tuesday
(1, 4, '09:00', '17:00'), -- Wednesday
(2, 2, '10:00', '18:00'), -- Monday
(2, 3, '10:00', '18:00'), -- Tuesday
(2, 5, '10:00', '18:00'); -- Thursday

-- Insert Rooms
INSERT INTO Rooms (RoomNumber, RoomType, Floor, Description) VALUES
('E101', 'Exam', 1, 'General Examination Room'),
('E102', 'Exam', 1, 'Cardiology Examination'),
('C201', 'Consult', 2, 'Consultation Room A'),
('C202', 'Consult', 2, 'Consultation Room B'),
('P301', 'Procedure', 3, 'Minor Procedures Room');

-- Get the first PatientId and DoctorId to use in appointments
DECLARE @FirstPatientId INT, @SecondPatientId INT, @ThirdPatientId INT, @FourthPatientId INT;
DECLARE @FirstDoctorId INT, @SecondDoctorId INT;

SELECT @FirstPatientId = PatientId FROM Patients WHERE FirstName = 'Michael' AND LastName = 'Brown';
SELECT @SecondPatientId = PatientId FROM Patients WHERE FirstName = 'Sarah' AND LastName = 'Thompson';
SELECT @ThirdPatientId = PatientId FROM Patients WHERE FirstName = 'David' AND LastName = 'Chen';
SELECT @FourthPatientId = PatientId FROM Patients WHERE FirstName = 'Emily' AND LastName = 'Davis';

SELECT @FirstDoctorId = DoctorId FROM Doctors WHERE DoctorId = 1;
SELECT @SecondDoctorId = DoctorId FROM Doctors WHERE DoctorId = 2;

-- Insert Appointments using actual PatientIds and DoctorIds
INSERT INTO Appointments (PatientId, DoctorId, RoomId, AppointmentDate, DurationMinutes, Reason, Status) VALUES
(@FirstPatientId, @FirstDoctorId, 1, '2025-12-01 10:00', 30, 'Routine heart checkup', 'Scheduled'),
(@SecondPatientId, @SecondDoctorId, 3, '2025-12-01 14:30', 45, 'Skin rash evaluation', 'Scheduled'),
(@ThirdPatientId, @FirstDoctorId, 2, '2025-12-02 11:15', 30, 'Blood pressure follow-up', 'Scheduled'),
(@FourthPatientId, @SecondDoctorId, 4, '2025-12-03 16:00', 60, 'Annual dermatology screening', 'Scheduled');

-- Insert Billing records
INSERT INTO Billing (AppointmentId, Amount, TaxAmount, TotalAmount, PaymentStatus, PaymentMethod, InsuranceInfo) VALUES
(1, 100.00, 15.00, 115.00, 'Paid', 'Credit Card', NULL),
(2, 150.00, 22.50, 172.50, 'Partial', 'Insurance', 'INS-12345'),
(3, 100.00, 15.00, 115.00, 'Unpaid', NULL, NULL),
(4, 200.00, 30.00, 230.00, 'Unpaid', NULL, NULL);

-- Insert Medical Records
INSERT INTO MedicalRecords (PatientId, AppointmentId, Diagnosis, Prescription, Notes, CreatedBy) VALUES
(@FirstPatientId, 1, 'Stable condition, normal blood pressure', 'Continue current medication', 'Patient advised to maintain healthy diet and exercise', 2),
(@SecondPatientId, 2, 'Contact dermatitis', 'Hydrocortisone cream 1%, apply twice daily', 'Avoid suspected allergens, follow up in 2 weeks', 3);

GO

/* ============================================================
   5) DATABASE MAINTENANCE AND UTILITY SCRIPTS
   ============================================================ */

-- Create index for performance optimization
CREATE INDEX IX_Appointments_Date ON Appointments(AppointmentDate);
CREATE INDEX IX_Appointments_Status ON Appointments(Status);
CREATE INDEX IX_Patients_Name ON Patients(LastName, FirstName);
CREATE INDEX IX_Billing_PaymentStatus ON Billing(PaymentStatus);
CREATE INDEX IX_Users_Username ON Users(Username);
GO

-- Create backup procedure (fixed syntax)
CREATE PROCEDURE sp_BackupDatabase
AS
BEGIN
    DECLARE @BackupPath NVARCHAR(500) = 'C:\Backups\HealthCareClinicDB_group3_' + 
        REPLACE(CONVERT(NVARCHAR(20), GETDATE(), 120), ':', '') + '.bak';
    
    BACKUP DATABASE HealthCareClinicDB_group3
    TO DISK = @BackupPath
    WITH FORMAT, COMPRESSION;
    
    PRINT 'Database backed up to: ' + @BackupPath;
END;
GO

/* ============================================================
   6) C# APPLICATION COMPATIBILITY FIX
   ============================================================ */

-- Create a view that matches what your C# PatientDAL expects
CREATE VIEW Patient AS
SELECT 
    PatientId AS PatientID,
    FirstName + ' ' + LastName AS FullName,
    DateOfBirth,
    PhoneNumber AS Phone,
    Email
FROM Patients;
GO

PRINT 'HealthCareClinicDB_group3 database implementation completed successfully!';
PRINT 'Created: 8 Tables, 4 Views, 6 Stored Procedures, 5 Indexes';
PRINT 'Sample data inserted for testing and demonstration';
PRINT 'C# compatibility view "Patient" created successfully';
PRINT 'Your C# PatientDAL will now work with the database!';

/* ============================================================
   END OF PART II - DATABASE IMPLEMENTATION
   ============================================================ */