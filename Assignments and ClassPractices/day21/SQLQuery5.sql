CREATE DATABASE BookStoreDB;
GO
USE BookStoreDB;

CREATE TABLE Books (
    Id INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(100),
    Author NVARCHAR(100),
    Price DECIMAL(10,2),
    Quantity INT
);

