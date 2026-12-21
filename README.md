This Project is created for AIUB c# final term project.
to run this project .. git clone (repo_link)
then go to your repository on your machine. Then open petCare.slnx with your visual studio as a project
then run this project .

project demo video Youtube:  https://youtu.be/fq5lUiFeUzY?si=KsuMuxkcNfsZVi7j

before this you need to create a database in MSSQL . The database ER query is bellow
/////////////////////////////////////////////////////////////////////////////////////////////////////////
IF DB_ID('PawCareDB') IS NULL
BEGIN
    CREATE DATABASE PawCareDB;
END
GO

USE PawCareDB;
GO

-- 2. Owners Table
CREATE TABLE Owners (
    OwnerId INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    Address VARCHAR(255)
);
GO

-- 3. Users Table
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL
    -- Admin / Veterinarian / Receptionist / Groomer
);
GO

-- 4. Pets Table
CREATE TABLE Pets (
    PetId INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    Name VARCHAR(100) NOT NULL,
    Species VARCHAR(50),
    Age INT,

    FOREIGN KEY (OwnerId) REFERENCES Owners(OwnerId)
);
GO

-- 5. Appointments Table
CREATE TABLE Appointments (
    AppointmentId INT IDENTITY(1,1) PRIMARY KEY,
    PetId INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Reason VARCHAR(255),
    Status VARCHAR(30) NOT NULL DEFAULT 'Scheduled',

    FOREIGN KEY (PetId) REFERENCES Pets(PetId)
);
GO

-- 6. MedicalRecords Table
CREATE TABLE MedicalRecords (
    RecordId INT IDENTITY(1,1) PRIMARY KEY,
    PetId INT NOT NULL,
    Diagnosis VARCHAR(255),
    Prescription VARCHAR(255),
    RecordDate DATETIME,

    FOREIGN KEY (PetId) REFERENCES Pets(PetId)
);
GO

-- 7. Vaccinations Table
CREATE TABLE Vaccinations (
    VaccinationId INT IDENTITY(1,1) PRIMARY KEY,
    PetId INT NOT NULL,
    VaccineName VARCHAR(100),
    VaccineDate DATETIME,

    FOREIGN KEY (PetId) REFERENCES Pets(PetId)
);
GO

-- 8. GroomingRecords Table
CREATE TABLE GroomingRecords (
    GroomingId INT IDENTITY(1,1) PRIMARY KEY,
    PetId INT NOT NULL,
    Service VARCHAR(100),
    GroomingDate DATETIME,

    FOREIGN KEY (PetId) REFERENCES Pets(PetId)
);
GO

-- 9. Bills Table
CREATE TABLE Bills (
    BillId INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentStatus VARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    BillDate DATETIME NOT NULL DEFAULT GETDATE(),

    FOREIGN KEY (AppointmentId) REFERENCES Appointments(AppointmentId)
);
GO

 ................................................................
 Now all set. Find you connection string and replace the connection string in programe.cs . 

 Run your Program by pressing F5.


 
