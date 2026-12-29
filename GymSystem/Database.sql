-- =====================================================================
-- Gym Membership Management System - Database Creation Script
-- Student: ITEC420 Student (22901510)
--
-- Run this script in SQL Server Object Explorer -> (LocalDB)\MSSQLLocalDB -> New Query
-- after running the project once so LocalDB attaches GymDB.mdf from App_Data.
-- =====================================================================

USE GymDB;
GO

-- Drop existing tables first (child tables before parent tables)
IF OBJECT_ID('Payments', 'U') IS NOT NULL DROP TABLE Payments;
IF OBJECT_ID('MemberMemberships', 'U') IS NOT NULL DROP TABLE MemberMemberships;
IF OBJECT_ID('MembershipPlans', 'U') IS NOT NULL DROP TABLE MembershipPlans;
IF OBJECT_ID('Members', 'U') IS NOT NULL DROP TABLE Members;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- Gym staff who log in to the system
CREATE TABLE Users (
    USERID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    USERNAME NVARCHAR(50) NOT NULL UNIQUE,
    PASSWORD NVARCHAR(50) NOT NULL,
    FULLNAME NVARCHAR(100) NOT NULL,
    ACTIVE BIT NOT NULL DEFAULT 1
);
GO

-- Gym members (STATUS = 'R' means active / registered)
CREATE TABLE Members (
    MEMBERNO NVARCHAR(20) NOT NULL PRIMARY KEY,
    NAME NVARCHAR(50) NOT NULL,
    SURNAME NVARCHAR(50) NOT NULL,
    PHONE NVARCHAR(20) NULL,
    EMAIL NVARCHAR(100) NULL,
    JOINDATE DATETIME NOT NULL DEFAULT GETDATE(),
    STATUS NVARCHAR(1) NOT NULL DEFAULT 'R'
);
GO

-- Membership plans (e.g. Monthly, Quarterly, Yearly)
CREATE TABLE MembershipPlans (
    PLANID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PLANNAME NVARCHAR(50) NOT NULL,
    PRICE DECIMAL(10,2) NOT NULL,
    DURATIONMONTHS INT NOT NULL,
    STATUS NVARCHAR(1) NOT NULL DEFAULT 'A'
);
GO

-- Links a member to a membership plan
CREATE TABLE MemberMemberships (
    MEMBERSHIPID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MEMBERNO NVARCHAR(20) NOT NULL,
    PLANID INT NOT NULL,
    STARTDATE DATETIME NOT NULL DEFAULT GETDATE(),
    ENDDATE DATETIME NOT NULL,
    STATUS NVARCHAR(1) NOT NULL DEFAULT 'A',
    CONSTRAINT FK_MemberMemberships_Members FOREIGN KEY (MEMBERNO) REFERENCES Members(MEMBERNO) ON DELETE CASCADE,
    CONSTRAINT FK_MemberMemberships_Plans FOREIGN KEY (PLANID) REFERENCES MembershipPlans(PLANID) ON DELETE CASCADE
);
GO

-- Payments made for memberships
CREATE TABLE Payments (
    PAYMENTID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MEMBERSHIPID INT NOT NULL,
    AMOUNT DECIMAL(10,2) NOT NULL,
    PAYMENTDATE DATETIME NOT NULL DEFAULT GETDATE(),
    STATUS NVARCHAR(1) NOT NULL DEFAULT 'P',
    CONSTRAINT FK_Payments_MemberMemberships FOREIGN KEY (MEMBERSHIPID) REFERENCES MemberMemberships(MEMBERSHIPID) ON DELETE CASCADE
);
GO

-- =====================================================================
-- Sample data
-- =====================================================================

-- Default staff login ->  username: admin   password: admin123
INSERT INTO Users (USERNAME, PASSWORD, FULLNAME, ACTIVE)
VALUES ('admin', 'admin123', 'Gym Staff Admin', 1);
GO

-- Sample members
INSERT INTO Members (MEMBERNO, NAME, SURNAME, PHONE, EMAIL, STATUS) VALUES ('MEM001', 'James', 'Wilson', '0801234567', 'james@email.com', 'R');
INSERT INTO Members (MEMBERNO, NAME, SURNAME, PHONE, EMAIL, STATUS) VALUES ('MEM002', 'Sarah', 'Ahmed', '0807654321', 'sarah@email.com', 'R');
INSERT INTO Members (MEMBERNO, NAME, SURNAME, PHONE, EMAIL, STATUS) VALUES ('MEM003', 'David', 'Okafor', '0809876543', 'david@email.com', 'R');
GO

-- Sample membership plans
INSERT INTO MembershipPlans (PLANNAME, PRICE, DURATIONMONTHS, STATUS) VALUES ('Monthly', 5000.00, 1, 'A');
INSERT INTO MembershipPlans (PLANNAME, PRICE, DURATIONMONTHS, STATUS) VALUES ('Quarterly', 13500.00, 3, 'A');
INSERT INTO MembershipPlans (PLANNAME, PRICE, DURATIONMONTHS, STATUS) VALUES ('Yearly', 48000.00, 12, 'A');
GO
