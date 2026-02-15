-- ========================================
-- Database Schema for Test Automation
-- ========================================

-- Users Table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    LastLoginAt DATETIME2 NULL,
    
    INDEX IX_Users_Username (Username),
    INDEX IX_Users_Email (Email),
    INDEX IX_Users_Status (Status)
);

-- Products Table
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Sku NVARCHAR(50) NOT NULL UNIQUE,
    Price DECIMAL(18, 2) NOT NULL,
    DiscountPrice DECIMAL(18, 2) NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    Category NVARCHAR(50) NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    
    INDEX IX_Products_Sku (Sku),
    INDEX IX_Products_Category (Category),
    INDEX IX_Products_Brand (Brand),
    INDEX IX_Products_Status (Status)
);

-- Sample Data for Users
INSERT INTO Users (Username, Email, FirstName, LastName, Status, CreatedAt)
VALUES 
    ('admin', 'admin@example.com', 'Admin', 'User', 'Active', GETUTCDATE()),
    ('john.doe', 'john.doe@example.com', 'John', 'Doe', 'Active', GETUTCDATE()),
    ('jane.smith', 'jane.smith@example.com', 'Jane', 'Smith', 'Active', GETUTCDATE()),
    ('bob.wilson', 'bob.wilson@example.com', 'Bob', 'Wilson', 'Inactive', GETUTCDATE());

-- Sample Data for Products
INSERT INTO Products (Name, Description, Sku, Price, DiscountPrice, StockQuantity, Category, Brand, Status, CreatedAt)
VALUES 
    ('Wireless Mouse', 'Ergonomic wireless mouse with 6 buttons', 'WM-001', 29.99, 24.99, 100, 'Electronics', 'TechBrand', 'Active', GETUTCDATE()),
    ('Mechanical Keyboard', 'RGB mechanical keyboard with blue switches', 'KB-001', 89.99, NULL, 50, 'Electronics', 'TechBrand', 'Active', GETUTCDATE()),
    ('USB-C Cable', '2 meter USB-C charging cable', 'CBL-001', 12.99, 9.99, 200, 'Accessories', 'CableCo', 'Active', GETUTCDATE()),
    ('Laptop Stand', 'Aluminum adjustable laptop stand', 'LS-001', 45.99, NULL, 0, 'Accessories', 'DeskMaster', 'OutOfStock', GETUTCDATE()),
    ('Webcam HD', '1080p HD webcam with microphone', 'WC-001', 69.99, 59.99, 75, 'Electronics', 'TechBrand', 'Active', GETUTCDATE());