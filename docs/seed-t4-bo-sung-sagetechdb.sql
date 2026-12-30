-- ============================================================================
-- Script don trung & bo sung du lieu mau T4 (30/12/2026) cho SageTechDB
-- Bao toan 100% du lieu goc v3.0 (UserId 1..3, CategoryId 1..3, ProductId 1..5,
-- VariantId 1..6, cac don ST-2026*, AuditLogs 1..2, InventoryTransactions 1..3).
-- Gan cac don Q1-Q4/2026 dung vao User & SKU that dang co trong DB.
-- Idempotent: chay lai nhieu lan khong bi trung ban ghi.
-- ============================================================================

USE [SageTechDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- ------------------------------------------------------------------------
    -- BUOC 1: Don sach cac ban ghi TRUNG da bi chen boi ban script truoc
    -- (Dung thu tu khoa ngoai NO_ACTION, KHONG cham vao du lieu goc ST-2026*)
    -- ------------------------------------------------------------------------
    DELETE FROM dbo.InventoryTransactions
    WHERE ReferenceCode = N'INIT-T4-2026'
       OR ReferenceCode LIKE N'ST2026%'
       OR VariantId IN (SELECT VariantId FROM dbo.ProductVariants WHERE SKU IN (N'MBA-M3-16-512-SIL', N'LOG-MX3S-GRAPHITE'));

    DELETE od
    FROM dbo.OrderDetails od
    INNER JOIN dbo.Orders o ON o.OrderId = od.OrderId
    WHERE o.OrderCode LIKE N'ST2026%';

    DELETE FROM dbo.Orders
    WHERE OrderCode LIKE N'ST2026%';

    DELETE FROM dbo.AuditLogs
    WHERE Detail LIKE N'%ST2026%';

    DELETE FROM dbo.ProductVariants
    WHERE SKU IN (N'MBA-M3-16-512-SIL', N'LOG-MX3S-GRAPHITE')
      AND NOT EXISTS (SELECT 1 FROM dbo.OrderDetails od WHERE od.VariantId = dbo.ProductVariants.VariantId);

    DELETE FROM dbo.Products
    WHERE Slug = N'chuot-logitech-mx-master-3s'
      AND NOT EXISTS (SELECT 1 FROM dbo.ProductVariants v WHERE v.ProductId = dbo.Products.ProductId);

    DELETE FROM dbo.Categories
    WHERE Slug IN (N'PHONE', N'ACCESSORY')
      AND NOT EXISTS (SELECT 1 FROM dbo.Products p WHERE p.CategoryId = dbo.Categories.CategoryId);

    DELETE FROM dbo.Users
    WHERE Email IN (N'quan.tran@sagetech.vn', N'huy.pham@sagetech.vn')
      AND NOT EXISTS (SELECT 1 FROM dbo.Orders o WHERE o.UserId = dbo.Users.UserId)
      AND NOT EXISTS (SELECT 1 FROM dbo.AuditLogs a WHERE a.AdminUserId = dbo.Users.UserId)
      AND NOT EXISTS (SELECT 1 FROM dbo.InventoryTransactions it WHERE it.CreatedByAdminId = dbo.Users.UserId);

    -- ------------------------------------------------------------------------
    -- BUOC 2: Lay tai khoan goc trong SageTechDB
    -- (Giu nguyen phamvanhuy@gmail.com dung 1 nhan + 4 huy = 20%/80% UAT-06)
    -- ------------------------------------------------------------------------
    DECLARE @AdminId INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Role IN (N'Admin', N'SuperAdmin') AND IsDeleted = 0 ORDER BY UserId);
    DECLARE @UserMainId INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Email = N'minhquan@gmail.com' AND IsDeleted = 0);

    IF @AdminId IS NULL
        THROW 50001, N'Khong tim thay tai khoan Admin trong dbo.Users.', 1;
    IF @UserMainId IS NULL
        THROW 50002, N'Khong tim thay tai khoan minhquan@gmail.com trong dbo.Users.', 1;

    DECLARE @UserMainName NVARCHAR(120) = (SELECT FullName FROM dbo.Users WHERE UserId = @UserMainId);
    DECLARE @UserMainPhone NVARCHAR(15) = (SELECT ISNULL(Phone, N'0909123456') FROM dbo.Users WHERE UserId = @UserMainId);

    -- ------------------------------------------------------------------------
    -- BUOC 3: Khai bao 15 don hang mau T4 (Q1-Q4/2026) dung SKU that trong DB
    -- ------------------------------------------------------------------------
    DECLARE @SeedOrders TABLE (
        OrderCode NVARCHAR(40) PRIMARY KEY,
        CreatedAt DATETIME2 NOT NULL,
        PaymentMethod NVARCHAR(30) NOT NULL,
        OrderStatus NVARCHAR(40) NOT NULL,
        PaymentStatus NVARCHAR(40) NOT NULL,
        RequireVatInvoice BIT NOT NULL,
        TaxCode NVARCHAR(20) NULL,
        CompanyName NVARCHAR(200) NULL,
        InvoiceEmail NVARCHAR(150) NULL,
        InvoiceNo NVARCHAR(60) NULL
    );

    INSERT INTO @SeedOrders VALUES
        -- Q1 / 2026
        (N'ST-T4-202602-01', '2026-02-14T10:20:00', N'COD',    N'Hoàn tất',     N'Đã thanh toán',   1, N'0312345678', N'Công ty TNHH Bình Minh', N'ketoan@binhminh.vn',  N'HD-2026-0001'),
        (N'ST-T4-202602-02', '2026-02-28T15:45:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   1, N'0318889999', N'Studio Kiến Trúc Mộc',   N'acc@mocstudio.vn',    N'HD-2026-0002'),
        (N'ST-T4-202603-01', '2026-03-19T11:10:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   0, NULL,          NULL,                       NULL,                   NULL),
        -- Q2 / 2026 (co don hon hop 10%+8% va don huy)
        (N'ST-T4-202605-01', '2026-05-08T09:30:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   1, N'0318889999', N'Studio Kiến Trúc Mộc',   N'acc@mocstudio.vn',    N'HD-2026-0003'),
        (N'ST-T4-202606-01', '2026-06-12T16:15:00', N'COD',    N'Hoàn tất',     N'Đã thanh toán',   1, N'0312345678', N'Công ty TNHH Bình Minh', N'ketoan@binhminh.vn',  N'HD-2026-0004'),
        (N'ST-T4-202606-02', '2026-06-24T14:00:00', N'COD',    N'Đã hủy',       N'Chưa thanh toán', 0, NULL,          NULL,                       NULL,                   NULL),
        -- Q3 / 2026
        (N'ST-T4-202608-01', '2026-08-05T13:25:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   1, N'0318889999', N'Studio Kiến Trúc Mộc',   N'acc@mocstudio.vn',    N'HD-2026-0005'),
        (N'ST-T4-202608-02', '2026-08-21T17:05:00', N'COD',    N'Hoàn tất',     N'Đã thanh toán',   0, NULL,          NULL,                       NULL,                   NULL),
        (N'ST-T4-202609-01', '2026-09-17T10:50:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   1, N'0315556667', N'Agency Thiết Kế Lá',     N'finance@lastudio.vn', N'HD-2026-0006'),
        -- Q4 / 2026 (bo sung ben canh ST-202610-003, ST-202611-002, ST-202612-001, ST-202612-004..008)
        (N'ST-T4-202610-01', '2026-10-18T15:40:00', N'COD',    N'Hoàn tất',     N'Đã thanh toán',   1, N'0312345678', N'Công ty TNHH Bình Minh', N'ketoan@binhminh.vn',  N'HD-2026-0007'),
        (N'ST-T4-202611-01', '2026-11-16T14:30:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   1, N'0318889999', N'Studio Kiến Trúc Mộc',   N'acc@mocstudio.vn',    N'HD-2026-0008'),
        (N'ST-T4-202612-01', '2026-12-09T14:15:00', N'COD',    N'Hoàn tất',     N'Đã thanh toán',   1, N'0318889999', N'Studio Kiến Trúc Mộc',   N'acc@mocstudio.vn',    N'HD-2026-0009'),
        (N'ST-T4-202612-02', '2026-12-18T16:20:00', N'VietQR', N'Hoàn tất',     N'Đã thanh toán',   1, N'0312345678', N'Công ty TNHH Bình Minh', N'ketoan@binhminh.vn',  NULL),
        (N'ST-T4-202612-03', '2026-12-27T13:00:00', N'COD',    N'Chờ xác nhận', N'Chưa thanh toán', 0, NULL,          NULL,                       NULL,                   NULL),
        (N'ST-T4-202612-04', '2026-12-28T10:45:00', N'COD',    N'Đang giao',    N'Chưa thanh toán', 0, NULL,          NULL,                       NULL,                   NULL);

    DECLARE @SeedItems TABLE (
        OrderCode NVARCHAR(40) NOT NULL,
        SKU NVARCHAR(60) NOT NULL,
        Qty INT NOT NULL
    );

    INSERT INTO @SeedItems VALUES
        (N'ST-T4-202602-01', N'IP16PM-256-TITAN',   1),
        (N'ST-T4-202602-02', N'ANK-NANO2-65W-BLK',  4),
        (N'ST-T4-202602-02', N'LOG-MX3S-GRAPH',     2),
        (N'ST-T4-202603-01', N'MBA-M3-16-256-STAR', 1),
        (N'ST-T4-202605-01', N'S25U-256-GRAY',      1),
        (N'ST-T4-202605-01', N'LOG-MX3S-GRAPH',     1),
        (N'ST-T4-202606-01', N'IP16PM-512-BLACK',   1),
        (N'ST-T4-202606-01', N'ANK-NANO2-65W-BLK',  2),
        (N'ST-T4-202606-02', N'MBA-M3-16-256-STAR', 1),
        (N'ST-T4-202608-01', N'IP16PM-512-BLACK',   1),
        (N'ST-T4-202608-02', N'LOG-MX3S-GRAPH',     3),
        (N'ST-T4-202608-02', N'ANK-NANO2-65W-BLK',  3),
        (N'ST-T4-202609-01', N'MBA-M3-16-256-STAR', 1),
        (N'ST-T4-202609-01', N'LOG-MX3S-GRAPH',     1),
        (N'ST-T4-202610-01', N'ANK-NANO2-65W-BLK',  5),
        (N'ST-T4-202611-01', N'IP16PM-256-TITAN',   1),
        (N'ST-T4-202611-01', N'LOG-MX3S-GRAPH',     1),
        (N'ST-T4-202612-01', N'ANK-NANO2-65W-BLK',  2),
        (N'ST-T4-202612-01', N'LOG-MX3S-GRAPH',     2),
        (N'ST-T4-202612-02', N'S25U-256-GRAY',      1),
        (N'ST-T4-202612-03', N'MBA-M3-16-256-STAR', 1),
        (N'ST-T4-202612-04', N'LOG-MX3S-GRAPH',     1),
        (N'ST-T4-202612-04', N'ANK-NANO2-65W-BLK',  1);

    -- Tinh snapshot & boc tach VAT nguoc tu gia that trong dbo.ProductVariants
    DECLARE @ResolvedLines TABLE (
        OrderCode NVARCHAR(40) NOT NULL,
        VariantId INT NOT NULL,
        SkuSnapshot NVARCHAR(60) NOT NULL,
        ProductNameSnapshot NVARCHAR(220) NOT NULL,
        Qty INT NOT NULL,
        UnitPriceInclVat DECIMAL(18,2) NOT NULL,
        CostPrice DECIMAL(18,2) NOT NULL,
        VatRate DECIMAL(5,2) NOT NULL,
        LineBeforeVat DECIMAL(18,2) NOT NULL,
        LineVat DECIMAL(18,2) NOT NULL
    );

    INSERT INTO @ResolvedLines
    SELECT
        si.OrderCode,
        v.VariantId,
        v.SKU,
        LEFT(p.ProductName + N' (' + ISNULL(v.Capacity, N'') + N' - ' + ISNULL(v.ColorName, N'') + N')', 220),
        si.Qty,
        v.SalePriceInclVat,
        v.CostPrice,
        p.VatRate,
        CAST(ROUND(CAST(v.SalePriceInclVat * si.Qty AS DECIMAL(18,4)) / (1.0 + p.VatRate / 100.0), 0) AS DECIMAL(18,2)),
        CAST((v.SalePriceInclVat * si.Qty) - ROUND(CAST(v.SalePriceInclVat * si.Qty AS DECIMAL(18,4)) / (1.0 + p.VatRate / 100.0), 0) AS DECIMAL(18,2))
    FROM @SeedItems si
    INNER JOIN dbo.ProductVariants v ON v.SKU = si.SKU
    INNER JOIN dbo.Products p ON p.ProductId = v.ProductId;

    DECLARE @InsertedOrders TABLE (
        OrderId INT NOT NULL,
        OrderCode NVARCHAR(40) NOT NULL,
        OrderStatus NVARCHAR(40) NOT NULL,
        CreatedAt DATETIME2 NOT NULL
    );

    INSERT INTO dbo.Orders (
        OrderCode, CreatedAt, UserId, CustomerName, Phone, Address,
        TotalBeforeVat, TotalVat, DiscountAmount, GrandTotal,
        PaymentMethod, OrderStatus, PaymentStatus,
        RequireVatInvoice, TaxCode, CompanyName, InvoiceEmail, InvoiceNo
    )
    OUTPUT INSERTED.OrderId, INSERTED.OrderCode, INSERTED.OrderStatus, INSERTED.CreatedAt INTO @InsertedOrders
    SELECT
        so.OrderCode,
        so.CreatedAt,
        @UserMainId,
        @UserMainName,
        @UserMainPhone,
        N'123 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh',
        totals.TotalBeforeVat,
        totals.TotalVat,
        0.00,
        totals.TotalBeforeVat + totals.TotalVat,
        so.PaymentMethod,
        so.OrderStatus,
        so.PaymentStatus,
        so.RequireVatInvoice,
        so.TaxCode,
        so.CompanyName,
        so.InvoiceEmail,
        so.InvoiceNo
    FROM @SeedOrders so
    INNER JOIN (
        SELECT OrderCode, SUM(LineBeforeVat) AS TotalBeforeVat, SUM(LineVat) AS TotalVat
        FROM @ResolvedLines
        GROUP BY OrderCode
    ) totals ON totals.OrderCode = so.OrderCode
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Orders o WHERE o.OrderCode = so.OrderCode);

    INSERT INTO dbo.OrderDetails (
        OrderId, VariantId, SkuSnapshot, ProductNameSnapshot, Quantity,
        UnitPriceInclVatAtSale, CostPriceAtSale, VatRateAtSale
    )
    SELECT
        io.OrderId, rl.VariantId, rl.SkuSnapshot, rl.ProductNameSnapshot, rl.Qty,
        rl.UnitPriceInclVat, rl.CostPrice, rl.VatRate
    FROM @InsertedOrders io
    INNER JOIN @ResolvedLines rl ON rl.OrderCode = io.OrderCode;

    INSERT INTO dbo.InventoryTransactions (VariantId, CreatedByAdminId, Type, Quantity, UnitCost, ReferenceCode, CreatedAt)
    SELECT rl.VariantId, @AdminId, N'EXPORT', rl.Qty, rl.CostPrice, io.OrderCode, io.CreatedAt
    FROM @InsertedOrders io
    INNER JOIN @ResolvedLines rl ON rl.OrderCode = io.OrderCode;

    INSERT INTO dbo.InventoryTransactions (VariantId, CreatedByAdminId, Type, Quantity, UnitCost, ReferenceCode, CreatedAt)
    SELECT rl.VariantId, @AdminId, N'RETURN', rl.Qty, rl.CostPrice, io.OrderCode, DATEADD(HOUR, 2, io.CreatedAt)
    FROM @InsertedOrders io
    INNER JOIN @ResolvedLines rl ON rl.OrderCode = io.OrderCode
    WHERE io.OrderStatus = N'Đã hủy';

    IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Orders' AND Action = N'SEED_T4_DASHBOARD')
        INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
        VALUES (@AdminId, N'Orders', N'SEED_T4_DASHBOARD', N'Bổ sung 15 đơn hàng mẫu Q1–Q4/2026 (đủ VAT 10%/8%, HĐĐT chờ xuất & COD đang xử lý) phục vụ test Dashboard.', '2026-12-30T15:00:00');

    COMMIT TRANSACTION;
    PRINT N'DA DON TRUNG VA BO SUNG DU LIEU MAU T4 SACH SE!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@ErrMsg, 16, 1);
END CATCH;
GO
