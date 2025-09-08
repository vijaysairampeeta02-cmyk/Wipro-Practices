use wiprocut
select * from Employee1

CREATE TABLE Employee (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Salary DECIMAL(10,2) NOT NULL,
    Department NVARCHAR(50) NOT NULL
);
create database Company
use Company

INSERT INTO Employee (Name, Email, Salary, Department)
VALUES 
('John Doe', 'john@example.com', 60000, 'IT'),
('Jane Smith', 'jane@example.com', 75000, 'HR'),
('Mike Johnson', 'mike@example.com', 50000, 'Finance'),
('David Miller', 'david@example.com', 55000, 'Marketing');


CREATE TABLE Department (
    DepartmentId INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL
);

INSERT INTO Department (DepartmentName)
VALUES 
('IT'),
('HR'),
('Finance'),
('Marketing');

use Company
ALTER TABLE Department ADD Name NVARCHAR(100) NOT NULL DEFAULT('');

CREATE DATABASE CompanyDB;

USE CompanyDB;

CREATE TABLE Department (
    DepartmentId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Customer (
    CustomerId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    DepartmentId INT FOREIGN KEY REFERENCES Department(DepartmentId)
);

INSERT INTO Department (Name) VALUES ('HR'), ('IT'), ('Finance');
INSERT INTO Customer (Name, Email, DepartmentId)
VALUES ('Vijay', 'vijay@test.com', 1),
       ('Sai', 'sai@test.com', 2),
       ('Ram', 'ram@test.com', 3);
