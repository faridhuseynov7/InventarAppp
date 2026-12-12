IF DB_ID('InventoryDB') IS NULL
    CREATE DATABASE InventoryDB;
GO
USE InventoryDB;
GO

IF OBJECT_ID('Assignments', 'U') IS NOT NULL DROP TABLE Assignments;
IF OBJECT_ID('Items', 'U') IS NOT NULL DROP TABLE Items;
IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Employees', 'U') IS NOT NULL DROP TABLE Employees;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE Items (
    ItemId INT PRIMARY KEY IDENTITY(1,1),
    ItemName NVARCHAR(150) NOT NULL,
    SerialNumber NVARCHAR(100) UNIQUE NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    PurchaseDate DATETIME NULL
);

CREATE TABLE Employees (
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Department NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE Assignments (
    AssignmentId INT PRIMARY KEY IDENTITY(1,1),
    ItemId INT NOT NULL FOREIGN KEY REFERENCES Items(ItemId),
    EmployeeId INT NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeId),
    AssignedDate DATETIME NOT NULL DEFAULT GETDATE(),
    ReturnDate DATETIME NULL
);

CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(30) NOT NULL -- 'Admin' və ya 'Operator'
);
GO

INSERT INTO Categories (CategoryName) VALUES
(N'Noutbuk'),
(N'Monitor'),
(N'Telefon'),
(N'Ofis Avadanlığı'),
(N'Şəbəkə Avadanlığı');

INSERT INTO Items (ItemName, SerialNumber, CategoryId, PurchaseDate) VALUES
(N'MacBook Pro 14 M3', 'SN-MBP-001', 1, '2025-02-15'),
(N'Dell UltraSharp 27"', 'SN-MON-002', 2, '2025-03-10'),
(N'Lenovo ThinkPad X1', 'SN-LNV-003', 1, '2025-04-05'),
(N'iPhone 15 Pro', 'SN-IPH-004', 3, '2025-05-20'),
(N'HP LaserJet Pro', 'SN-PRN-005', 4, '2024-11-12'),
(N'Cisco Catalyst 2960', 'SN-NET-006', 5, '2025-01-18');

INSERT INTO Employees (FullName, Department, Email) VALUES
(N'Fərid Hüseynov', N'İT Departamenti', 'ferid.inv@company.az'),
(N'Ofelya Əliyeva', N'DevOps və Sistem İdarəetməsi', 'ofelya.inv@company.az'),
(N'Rəşad Quliyev', N'Maliyyə Şöbəsi', 'reshad.inv@company.az'),
(N'Aynur Məmmədova', N'İnsan Resursları', 'aynur.inv@company.az');

INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
('admin', '1234', N'Fərid Hüseynov (Sistem Admini)', 'Admin'),
('operator', '1234', N'Ofelya Əliyeva (Anbar Operatoru)', 'Operator');

INSERT INTO Assignments (ItemId, EmployeeId, AssignedDate, ReturnDate) VALUES
(1, 1, DATEADD(DAY, -5, GETDATE()), NULL),
(2, 2, DATEADD(DAY, -3, GETDATE()), NULL);
GO
