-- 1. Create Users Table

DROP TABLE IF EXISTS Notifications;
DROP TABLE IF EXISTS PreventiveHealthAlerts;
DROP TABLE IF EXISTS VirtualConsultations;
DROP TABLE IF EXISTS HealthInsurance;
DROP TABLE IF EXISTS Doctors;
DROP TABLE IF EXISTS SocialLogin;
DROP TABLE IF EXISTS Users;

USE UniversityHealthInsurance;




CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Password NVARCHAR(255)
);

-- 2. Create SocialLogin Table
CREATE TABLE SocialLogin (
    SocialLoginID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    ProviderName NVARCHAR(50),
    ProviderID NVARCHAR(100),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- 3. Create Doctors Table
CREATE TABLE Doctors (
    DoctorID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100),
    Specialization NVARCHAR(50),
    LicenseNumber NVARCHAR(50) UNIQUE
);

-- 4. Create HealthInsurance Table
CREATE TABLE HealthInsurance (
    InsuranceID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    PolicyDetails NVARCHAR(255),
    ExpiryDate DATE,
    Status NVARCHAR(50) CHECK (Status IN ('Active', 'Inactive')),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- 5. Create VirtualConsultations Table
CREATE TABLE VirtualConsultations (
    ConsultationID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    DoctorID INT,
    ConsultationDate DATETIME,
    ConsultationNotes NVARCHAR(255),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (DoctorID) REFERENCES Doctors(DoctorID)
);

-- 6. Create PreventiveHealthAlerts Table
CREATE TABLE PreventiveHealthAlerts (
    AlertID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    AlertType NVARCHAR(100),
    AlertDate DATE,
    Status NVARCHAR(50) CHECK (Status IN ('Active', 'Inactive')),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- 7. Create Notifications Table
CREATE TABLE Notifications (
    NotificationID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    NotificationMessage NVARCHAR(255),
    NotificationDate DATETIME,
    Status NVARCHAR(50) CHECK (Status IN ('Read', 'Unread')),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
