-- ContactsDB schema + sample data
-- Run in SQL Server Management Studio (or sqlcmd) against your local instance.

IF DB_ID('ContactsDB') IS NULL
    CREATE DATABASE ContactsDB;
GO

USE ContactsDB;
GO

IF OBJECT_ID('dbo.Contacts', 'U') IS NOT NULL DROP TABLE dbo.Contacts;
IF OBJECT_ID('dbo.Countries', 'U') IS NOT NULL DROP TABLE dbo.Countries;
GO

CREATE TABLE dbo.Countries
(
    CountryID   INT IDENTITY(1,1) PRIMARY KEY,
    CountryName NVARCHAR(100) NOT NULL UNIQUE,
    Code        NVARCHAR(10)  NOT NULL,
    PhoneCode   NVARCHAR(10)  NOT NULL
);
GO

CREATE TABLE dbo.Contacts
(
    ContactID   INT IDENTITY(1,1) PRIMARY KEY,
    FirstName   NVARCHAR(50)  NOT NULL,
    LastName    NVARCHAR(50)  NOT NULL,
    Email       NVARCHAR(100) NOT NULL,
    Phone       NVARCHAR(20)  NOT NULL,
    Address     NVARCHAR(200) NOT NULL,
    DateOfBirth DATETIME      NOT NULL,
    CountryID   INT           NOT NULL
        CONSTRAINT FK_Contacts_Countries REFERENCES dbo.Countries(CountryID),
    ImagePath   NVARCHAR(250) NULL
);
GO

INSERT INTO dbo.Countries (CountryName, Code, PhoneCode) VALUES
    (N'Egypt',                N'EG', N'+20'),
    (N'Saudi Arabia',         N'SA', N'+966'),
    (N'United Arab Emirates', N'AE', N'+971'),
    (N'United Kingdom',       N'GB', N'+44'),
    (N'United States',        N'US', N'+1');
GO

INSERT INTO dbo.Contacts (FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath) VALUES
    (N'Ahmed', N'Hassan', N'ahmed.hassan@example.com', N'0100000001', N'Cairo',      '1998-04-12', 1, NULL),
    (N'Sara',  N'Ali',    N'sara.ali@example.com',     N'0100000002', N'Alexandria', '2000-09-03', 1, NULL),
    (N'John',  N'Smith',  N'john.smith@example.com',   N'0200000003', N'London',     '1995-01-27', 4, NULL);
GO
