create database DocAppointDb;

use DocAppointDb;

-- Users Table
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role NVARCHAR(20) NOT NULL, -- 'User' or 'Admin'
    City NVARCHAR(50),
    ImagePath NVARCHAR(200)
);

-- Specializations Table
CREATE TABLE Specializations (
    SpecializationId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
);

-- Doctors Table
CREATE TABLE Doctors (
    DoctorId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    SpecializationId INT FOREIGN KEY REFERENCES Specializations(SpecializationId),
    RatingAverage FLOAT DEFAULT 0,
    RatingCount INT DEFAULT 0,
    ImagePath NVARCHAR(200)
);

-- Appointments Table
CREATE TABLE Appointments (
    AppointmentId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    DoctorId INT FOREIGN KEY REFERENCES Doctors(DoctorId),
    AppointmentDate DATE NOT NULL,
    TimeSlot TIME NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Cancelled
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Ratings Table
CREATE TABLE Ratings (
    RatingId INT PRIMARY KEY IDENTITY(1,1),
    DoctorId INT FOREIGN KEY REFERENCES Doctors(DoctorId),
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    Stars INT NOT NULL, -- 1 to 5
    Comment NVARCHAR(250),
    CreatedAt DATETIME DEFAULT GETDATE()
);

--For user
INSERT INTO Users (Username, Email, PasswordHash, Role, City)
VALUES ('admin', 'admin@fracto.com', 'admin123', 'Admin', 'Hyderabad');

-- Add Doctors
INSERT INTO Doctors (Name, City, SpecializationId) VALUES
('Dr.Nagarjuna', 'Vijayawada', 1),
('Dr.Dr. Padmaja', 'Hyderabad', 2),
('Dr. Bhanu Praveen Naidu', 'Hyderabad', 3),
('Dr. Ch Murali Krishna', 'Vijayawada', 4),
('Dr. Ramamoorthy N', 'Chennai', 5),
('Dr. Manohar C V', 'Bangalore', 6),
('Dr. Mansi Shah', 'Mumbai', 7),
('Dr. Pradyumna J. Oak', 'Thrivunanthpuram', 8);


-- Add Specializations
INSERT INTO Specializations (Name) VALUES
('Cardiologist'),('Obstetrics & Gynaecology'),(' Diabetes Mellitus'), 
('Dentist'), ('Surgeon'),('Orthopedics'), ('Neurologist'), ('radiologist');

