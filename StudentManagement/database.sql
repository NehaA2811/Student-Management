-- Run this script in SQL Server Management Studio or Azure Data Studio
-- to create the database and Students table

CREATE DATABASE StudentManagementDb;
GO

USE StudentManagementDb;
GO

CREATE TABLE Students (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100)  NOT NULL,
    Email       NVARCHAR(150)  NOT NULL,
    Age         INT            NOT NULL,
    Course      NVARCHAR(100)  NOT NULL,
    CreatedDate DATETIME2      NOT NULL DEFAULT GETUTCDATE()
);
GO
