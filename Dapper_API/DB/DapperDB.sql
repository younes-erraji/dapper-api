CREATE DATABASE DapperDB;
GO
USE DapperDB
GO
CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    CreationDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdateDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsActive BIT NOT NULL DEFAULT 1
);
GO
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_CreatedAt ON Users(CreationDate);
GO
INSERT INTO Users (FirstName, LastName, Email, CreationDate) VALUES
('John', 'Doe', 'john.doe@email.com', '2024-01-15 10:30:00'),
('Jane', 'Smith', 'jane.smith@email.com', '2024-01-16 11:20:00'),
('Mike', 'Johnson', 'mike.johnson@email.com', '2024-01-17 14:45:00'),
('Sarah', 'Wilson', 'sarah.wilson@email.com', '2024-01-18 09:15:00'),
('David', 'Brown', 'david.brown@email.com', '2024-01-19 16:20:00'),
('Emily', 'Davis', 'emily.davis@email.com', '2024-01-20 13:10:00'),
('Chris', 'Miller', 'chris.miller@email.com', '2024-01-21 08:45:00'),
('Amanda', 'Taylor', 'amanda.taylor@email.com', '2024-01-22 12:30:00'),
('Robert', 'Anderson', 'robert.anderson@email.com', '2024-01-23 15:25:00'),
('Lisa', 'Thomas', 'lisa.thomas@email.com', '2024-01-24 17:40:00');
GO
CREATE TABLE Products (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(18,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO
CREATE TABLE Orders (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    OrderDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO
CREATE TABLE OrderItems (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrderId UNIQUEIDENTIFIER NOT NULL,
    ProductId UNIQUEIDENTIFIER NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
GO
