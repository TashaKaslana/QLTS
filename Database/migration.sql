USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'QLTS_DB')
BEGIN
    CREATE DATABASE QLTS_DB;
END
GO

USE QLTS_DB;
GO

-- Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(255) NOT NULL, -- In real app, should be hashed
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100),
        PhoneNumber NVARCHAR(20),
        Role NVARCHAR(20) NOT NULL, -- 'Admin', 'Client'
        Status NVARCHAR(20) NOT NULL DEFAULT N'Hoạt động', -- 'Hoạt động', 'Không hoạt động', 'Đã khóa'
        AvatarPath NVARCHAR(MAX)
    );
END
GO

-- Departments Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Departments')
BEGIN
    CREATE TABLE Departments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(MAX)
    );
END
GO

-- Assets Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Assets')
BEGIN
    CREATE TABLE Assets (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX),
        Price DECIMAL(18, 2) NOT NULL DEFAULT 0,
        Status NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động', -- 'Hoạt động', 'Hỏng', 'Bảo trì', 'Thanh lý'
        PurchaseDate DATETIME DEFAULT GETDATE(),
        DepartmentId INT,
        UserId INT,
        FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE SET NULL,
        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE SET NULL
    );
END
GO

-- Seed Data
-- Users
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role, Status)
    VALUES ('admin', 'admin', 'Administrator', 'admin@qlts.com', '0123456789', 'Admin', N'Hoạt động');
END

IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'user')
BEGIN
    INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber, Role, Status)
    VALUES ('user', 'user', 'Normal User', 'user@qlts.com', '0987654321', 'Client', N'Hoạt động');
END

-- Departments
IF NOT EXISTS (SELECT * FROM Departments WHERE Name = 'CNTT')
BEGIN
    INSERT INTO Departments (Name, Description) VALUES (N'CNTT', N'Công nghệ thông tin');
END

IF NOT EXISTS (SELECT * FROM Departments WHERE Name = N'Nhân sự')
BEGIN
    INSERT INTO Departments (Name, Description) VALUES (N'Nhân sự', N'Quản lý nhân sự');
END

-- Assets
-- We need to get IDs for FKs to be safe
DECLARE @DeptCNTT INT = (SELECT Id FROM Departments WHERE Name = 'CNTT');
DECLARE @DeptHR INT = (SELECT Id FROM Departments WHERE Name = N'Nhân sự');

IF NOT EXISTS (SELECT * FROM Assets WHERE Name = 'Laptop Dell')
BEGIN
    INSERT INTO Assets (Name, Description, Price, Status, DepartmentId)
    VALUES ('Laptop Dell', N'Laptop cho nhân viên mới', 1500, N'Hoạt động', @DeptCNTT);
END

IF NOT EXISTS (SELECT * FROM Assets WHERE Name = N'Máy in HP')
BEGIN
    INSERT INTO Assets (Name, Description, Price, Status, DepartmentId)
    VALUES (N'Máy in HP', N'Máy in màu', 300, N'Bảo trì', @DeptHR);
END
GO
