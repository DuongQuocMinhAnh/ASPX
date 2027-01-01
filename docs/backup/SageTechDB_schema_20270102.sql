/*
 * SageTechDB — Schema Backup Script (DDL chuẩn khớp CSDL thực tế)
 * Ngày xuất: 02/01/2027 (nhánh minhanh — T7 Ghép nối & UAT)
 * SQL Server: .\SQLEXPRESS (MSSQL 16 / tương thích SQL Server 2019+ & LocalDB)
 * Lưu ý: Script tạo mới cấu trúc 9 bảng cốt lõi, 9 khóa ngoại (NO ACTION) và 5 Unique Index.
 *        Dùng kèm file backup đầy đủ dữ liệu: docs/backup/SageTechDB_20270102.bak
 */

IF DB_ID(N'SageTechDB') IS NULL
BEGIN
    CREATE DATABASE [SageTechDB];
END
GO

USE [SageTechDB];
GO

-- 1. Categories
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        CategoryId INT IDENTITY(1,1) NOT NULL,
        Name       NVARCHAR(100) NOT NULL,
        Slug       NVARCHAR(120) NOT NULL,
        IsActive   BIT NOT NULL,
        CONSTRAINT PK_Categories PRIMARY KEY CLUSTERED (CategoryId)
    );
    CREATE UNIQUE NONCLUSTERED INDEX IX_Categories_Slug ON dbo.Categories (Slug);
END
GO

-- 2. Brands
IF OBJECT_ID(N'dbo.Brands', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Brands (
        BrandId   INT IDENTITY(1,1) NOT NULL,
        BrandName NVARCHAR(100) NOT NULL,
        IsActive  BIT NOT NULL,
        CONSTRAINT PK_Brands PRIMARY KEY CLUSTERED (BrandId)
    );
END
GO

-- 3. Users
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId       INT IDENTITY(1,1) NOT NULL,
        FullName     NVARCHAR(120) NOT NULL,
        Email        NVARCHAR(150) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        Phone        NVARCHAR(15) NULL,
        Role         NVARCHAR(20) NOT NULL,
        IsActive     BIT NOT NULL,
        IsDeleted    BIT NOT NULL,
        CreatedAt    DATETIME NOT NULL,
        DeletedAt    DATETIME NULL,
        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserId)
    );
    CREATE UNIQUE NONCLUSTERED INDEX IX_Users_Email ON dbo.Users (Email);
END
GO

-- 4. Products
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        ProductId       INT IDENTITY(1,1) NOT NULL,
        ProductName     NVARCHAR(200) NOT NULL,
        Slug            NVARCHAR(220) NOT NULL,
        CategoryId      INT NOT NULL,
        BrandId         INT NOT NULL,
        ShortStory      NVARCHAR(1000) NULL,
        SpecsJson       NVARCHAR(MAX) NULL,
        VatRate         DECIMAL(5,2) NOT NULL,
        WarrantyText    NVARCHAR(100) NULL,
        TintHex         NVARCHAR(20) NULL,
        DefaultImageUrl NVARCHAR(500) NULL,
        IsActive        BIT NOT NULL,
        CONSTRAINT PK_Products PRIMARY KEY CLUSTERED (ProductId),
        CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (CategoryId) ON DELETE NO ACTION,
        CONSTRAINT FK_Products_Brands FOREIGN KEY (BrandId) REFERENCES dbo.Brands (BrandId) ON DELETE NO ACTION
    );
    CREATE UNIQUE NONCLUSTERED INDEX IX_Products_Slug ON dbo.Products (Slug);
END
GO

-- 5. ProductVariants
IF OBJECT_ID(N'dbo.ProductVariants', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductVariants (
        VariantId        INT IDENTITY(1,1) NOT NULL,
        ProductId        INT NOT NULL,
        SKU              NVARCHAR(60) NOT NULL,
        Capacity         NVARCHAR(50) NULL,
        ColorName        NVARCHAR(50) NULL,
        ColorHex         NVARCHAR(20) NULL,
        TintHex          NVARCHAR(20) NULL,
        CostPrice        DECIMAL(18,2) NOT NULL,
        SalePriceInclVat DECIMAL(18,2) NOT NULL,
        StockQty         INT NOT NULL,
        ImageUrl         NVARCHAR(500) NULL,
        IsActive         BIT NOT NULL,
        CONSTRAINT PK_ProductVariants PRIMARY KEY CLUSTERED (VariantId),
        CONSTRAINT FK_ProductVariants_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products (ProductId) ON DELETE NO ACTION
    );
    CREATE UNIQUE NONCLUSTERED INDEX IX_ProductVariants_SKU ON dbo.ProductVariants (SKU);
END
GO

-- 6. Orders
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders (
        OrderId           INT IDENTITY(1,1) NOT NULL,
        OrderCode         NVARCHAR(40) NOT NULL,
        CreatedAt         DATETIME NOT NULL,
        UserId            INT NOT NULL,
        CustomerName      NVARCHAR(120) NOT NULL,
        Phone             NVARCHAR(15) NOT NULL,
        Address           NVARCHAR(300) NOT NULL,
        TotalBeforeVat    DECIMAL(18,2) NOT NULL,
        TotalVat          DECIMAL(18,2) NOT NULL,
        DiscountAmount    DECIMAL(18,2) NOT NULL,
        GrandTotal        DECIMAL(18,2) NOT NULL,
        PaymentMethod     NVARCHAR(30) NOT NULL,
        OrderStatus       NVARCHAR(40) NOT NULL,
        PaymentStatus     NVARCHAR(40) NOT NULL,
        RequireVatInvoice BIT NOT NULL,
        TaxCode           NVARCHAR(20) NULL,
        CompanyName       NVARCHAR(200) NULL,
        InvoiceEmail      NVARCHAR(150) NULL,
        InvoiceNo         NVARCHAR(60) NULL,
        CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (OrderId),
        CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE NO ACTION
    );
    CREATE UNIQUE NONCLUSTERED INDEX IX_Orders_OrderCode ON dbo.Orders (OrderCode);
END
GO

-- 7. OrderDetails
IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderDetails (
        OrderDetailId          INT IDENTITY(1,1) NOT NULL,
        OrderId                INT NOT NULL,
        VariantId              INT NOT NULL,
        SkuSnapshot            NVARCHAR(60) NOT NULL,
        ProductNameSnapshot    NVARCHAR(220) NOT NULL,
        Quantity               INT NOT NULL,
        UnitPriceInclVatAtSale DECIMAL(18,2) NOT NULL,
        CostPriceAtSale        DECIMAL(18,2) NOT NULL,
        VatRateAtSale          DECIMAL(5,2) NOT NULL,
        CONSTRAINT PK_OrderDetails PRIMARY KEY CLUSTERED (OrderDetailId),
        CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders (OrderId) ON DELETE NO ACTION,
        CONSTRAINT FK_OrderDetails_ProductVariants FOREIGN KEY (VariantId) REFERENCES dbo.ProductVariants (VariantId) ON DELETE NO ACTION
    );
END
GO

-- 8. InventoryTransactions
IF OBJECT_ID(N'dbo.InventoryTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InventoryTransactions (
        TransId          INT IDENTITY(1,1) NOT NULL,
        VariantId        INT NOT NULL,
        CreatedByAdminId INT NOT NULL,
        Type             NVARCHAR(30) NOT NULL,
        Quantity         INT NOT NULL,
        UnitCost         DECIMAL(18,2) NOT NULL,
        ReferenceCode    NVARCHAR(60) NULL,
        CreatedAt        DATETIME NOT NULL,
        CONSTRAINT PK_InventoryTransactions PRIMARY KEY CLUSTERED (TransId),
        CONSTRAINT FK_InventoryTransactions_ProductVariants FOREIGN KEY (VariantId) REFERENCES dbo.ProductVariants (VariantId) ON DELETE NO ACTION,
        CONSTRAINT FK_InventoryTransactions_Users FOREIGN KEY (CreatedByAdminId) REFERENCES dbo.Users (UserId) ON DELETE NO ACTION
    );
END
GO

-- 9. AuditLogs
IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs (
        LogId       INT IDENTITY(1,1) NOT NULL,
        AdminUserId INT NOT NULL,
        Module      NVARCHAR(60) NOT NULL,
        Action      NVARCHAR(100) NOT NULL,
        Detail      NVARCHAR(1000) NULL,
        CreatedAt   DATETIME NOT NULL,
        CONSTRAINT PK_AuditLogs PRIMARY KEY CLUSTERED (LogId),
        CONSTRAINT FK_AuditLogs_Users FOREIGN KEY (AdminUserId) REFERENCES dbo.Users (UserId) ON DELETE NO ACTION
    );
END
GO
