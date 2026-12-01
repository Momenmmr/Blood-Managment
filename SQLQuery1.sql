CREATE DATABASE BloodBankDB;
GO

USE BloodBankDB;
GO

CREATE TABLE Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Password NVARCHAR(255) NOT NULL
);
GO

CREATE TABLE Donors
(
    DonorID NVARCHAR(20) PRIMARY KEY,
    DonorName NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    BloodType NVARCHAR(3) NOT NULL,
    Phone NVARCHAR(20)
);
GO

CREATE TABLE Inventory
(
    BloodType NVARCHAR(3) PRIMARY KEY,
    AvailableUnits INT NOT NULL,
    ReservedUnits INT NOT NULL
);
GO

CREATE TABLE Donations
(
    DonationID INT IDENTITY(1,1) PRIMARY KEY,
    DonorID NVARCHAR(20) NOT NULL,
    BloodType NVARCHAR(3) NOT NULL,
    UnitsDonated INT NOT NULL,
    DonationDate DATE NOT NULL,
    DonationStatus NVARCHAR(20) NOT NULL,
    FOREIGN KEY (DonorID) REFERENCES Donors(DonorID),
    FOREIGN KEY (BloodType) REFERENCES Inventory(BloodType)
);
GO

CREATE TABLE BloodRequests
(
    RequestID INT IDENTITY(1,1) PRIMARY KEY,
    PatientName NVARCHAR(100) NOT NULL,
    Hospital NVARCHAR(150) NOT NULL,
    BloodType NVARCHAR(3) NOT NULL,
    UnitsRequired INT NOT NULL,
    RequestDate DATE NOT NULL,
    Priority NVARCHAR(20) NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    FOREIGN KEY (BloodType) REFERENCES Inventory(BloodType)
);
GO

INSERT INTO Inventory (BloodType, AvailableUnits, ReservedUnits)
VALUES
('A+',0,0),
('A-',0,0),
('B+',0,0),
('B-',0,0),
('AB+',0,0),
('AB-',0,0),
('O+',0,0),
('O-',0,0);
GO

SELECT * FROM Users;
GO

SELECT * FROM Donors;
GO

SELECT * FROM Inventory;
GO

SELECT * FROM Donations;
GO

SELECT * FROM BloodRequests;
GO