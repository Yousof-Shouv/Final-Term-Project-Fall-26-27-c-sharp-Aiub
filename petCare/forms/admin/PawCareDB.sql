IF DB_ID(N'PawCareDB') IS NULL
BEGIN
    CREATE DATABASE PawCareDB;
END
GO

USE PawCareDB;
GO

IF OBJECT_ID(N'dbo.Owners', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Owners
    (
        OwnerId INT IDENTITY(1,1) PRIMARY KEY,
        Name VARCHAR(100) NOT NULL,
        Phone VARCHAR(20) NULL,
        Address VARCHAR(255) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username VARCHAR(50) NOT NULL UNIQUE,
        Password VARCHAR(100) NOT NULL,
        Role VARCHAR(20) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Pets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pets
    (
        PetId INT IDENTITY(1,1) PRIMARY KEY,
        OwnerId INT NOT NULL,
        Name VARCHAR(100) NOT NULL,
        Species VARCHAR(50) NULL,
        Age INT NULL,
        FOREIGN KEY (OwnerId) REFERENCES dbo.Owners(OwnerId)
    );
END
GO

IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments
    (
        AppointmentId INT IDENTITY(1,1) PRIMARY KEY,
        PetId INT NOT NULL,
        AppointmentDate DATETIME NOT NULL,
        Reason VARCHAR(255) NULL,
        Status VARCHAR(30) NOT NULL DEFAULT 'Scheduled',
        FOREIGN KEY (PetId) REFERENCES dbo.Pets(PetId)
    );
END
GO

IF OBJECT_ID(N'dbo.MedicalRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MedicalRecords
    (
        RecordId INT IDENTITY(1,1) PRIMARY KEY,
        PetId INT NOT NULL,
        Diagnosis VARCHAR(255) NULL,
        Prescription VARCHAR(255) NULL,
        RecordDate DATETIME NULL,
        FOREIGN KEY (PetId) REFERENCES dbo.Pets(PetId)
    );
END
GO

IF OBJECT_ID(N'dbo.Vaccinations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vaccinations
    (
        VaccinationId INT IDENTITY(1,1) PRIMARY KEY,
        PetId INT NOT NULL,
        VaccineName VARCHAR(100) NULL,
        VaccineDate DATETIME NULL,
        FOREIGN KEY (PetId) REFERENCES dbo.Pets(PetId)
    );
END
GO

IF OBJECT_ID(N'dbo.GroomingRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GroomingRecords
    (
        GroomingId INT IDENTITY(1,1) PRIMARY KEY,
        PetId INT NOT NULL,
        Service VARCHAR(100) NULL,
        GroomingDate DATETIME NULL,
        FOREIGN KEY (PetId) REFERENCES dbo.Pets(PetId)
    );
END
GO

IF OBJECT_ID(N'dbo.Bills', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bills
    (
        BillId INT IDENTITY(1,1) PRIMARY KEY,
        AppointmentId INT NOT NULL,
        Amount DECIMAL(10,2) NOT NULL,
        PaymentStatus VARCHAR(20) NOT NULL DEFAULT 'Unpaid',
        BillDate DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (AppointmentId) REFERENCES dbo.Appointments(AppointmentId)
    );
END
GO
