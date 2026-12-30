/*
 * Kiểm chứng & bổ sung dữ liệu mẫu T5 (31/12/2026) — SageTechDB
 * Nhánh: minhanh (Model & Database)
 * Mục tiêu:
 *   1. Bổ sung an toàn (không chèn trùng) các bản ghi AuditLogs mẫu cho các phân hệ:
 *      Inventory, Products, Orders, Users.
 *   2. Kiểm chứng sổ kho InventoryTransactions (IMPORT / EXPORT / RETURN).
 *   3. Kiểm chứng số liệu UAT-06 (huy.pham@sagetech.vn: 1 Hoàn tất / 4 Đã hủy = 20% / 80%).
 *
 * Lưu ý: An toàn khi chạy nhiều lần (idempotent).
 */

USE [SageTechDB];
GO

SET NOCOUNT ON;

DECLARE @AdminId INT = (
    SELECT TOP 1 UserId
    FROM dbo.Users
    WHERE Role = N'Admin' AND IsDeleted = 0
    ORDER BY UserId
);

IF @AdminId IS NULL
BEGIN
    RAISERROR (N'Không tìm thấy tài khoản Admin đang hoạt động trong dbo.Users.', 16, 1);
    RETURN;
END

-- 1. Bổ sung AuditLogs mẫu (chỉ chèn nếu chưa tồn tại Action + Detail tương ứng)
IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Inventory' AND Action = N'IMPORT_INIT')
BEGIN
    INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
    VALUES (@AdminId, N'Inventory', N'IMPORT_INIT',
            N'Nhập kho đầu kỳ (INIT-2026) cho toàn bộ biến thể sản phẩm đang kinh doanh.',
            '2026-01-10T09:00:00');
END

IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Products' AND Action IN (N'CREATE_SKU', N'CreateSKU'))
BEGIN
    INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
    VALUES (@AdminId, N'Products', N'CREATE_SKU',
            N'Khởi tạo danh mục sản phẩm mẫu (iPhone 16 Pro Max, Galaxy S25 Ultra, Dell XPS 13, MacBook Air M3, Anker 65W, Logitech MX 3S).',
            '2026-01-10T09:05:00');
END

IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Orders' AND Detail LIKE N'%ST20261203-UAT03%')
BEGIN
    INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
    VALUES (@AdminId, N'Orders', N'COMPLETE_ORDER',
            N'Hoàn tất đối soát VAT & xuất HĐĐT HD-2026-0011 cho đơn ST20261203-UAT03 (32.990.000 ₫).',
            '2026-12-03T11:00:00');
END

IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Orders' AND Detail LIKE N'%ST20261213-H4%')
BEGIN
    INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
    VALUES (@AdminId, N'Orders', N'CANCEL_ORDER',
            N'Hủy đơn ST20261213-H4 của Phạm Văn Hủy và hoàn kho 01 × LOG-MX3S-GRAPHITE.',
            '2026-12-13T20:25:00');
END

IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Users' AND Action = N'FLAG_HIGH_CANCEL')
BEGIN
    INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
    VALUES (@AdminId, N'Users', N'FLAG_HIGH_CANCEL',
            N'Đánh dấu theo dõi tài khoản huy.pham@sagetech.vn (1 hoàn tất / 4 hủy — tỉ lệ hủy 80% ≥ 40%).',
            '2026-12-13T20:30:00');
END

IF NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Module = N'Orders' AND Detail LIKE N'%ST20261228-T12P2%')
BEGIN
    INSERT INTO dbo.AuditLogs (AdminUserId, Module, Action, Detail, CreatedAt)
    VALUES (@AdminId, N'Orders', N'APPROVE_ORDER',
            N'Duyệt giao đơn ST20261228-T12P2 của Trần Minh Quân sang trạng thái Đang giao.',
            '2026-12-28T11:00:00');
END
GO

-- 2. Kiểm chứng sổ kho InventoryTransactions theo loại giao dịch
SELECT
    Type AS [LoaiGiaoDich],
    COUNT(*) AS [SoDong],
    SUM(Quantity) AS [TongSoLuong]
FROM dbo.InventoryTransactions
GROUP BY Type
ORDER BY Type;

-- 3. Kiểm chứng số lượng AuditLogs theo phân hệ
SELECT
    Module AS [PhanHe],
    COUNT(*) AS [SoBanGhi]
FROM dbo.AuditLogs
GROUP BY Module
ORDER BY Module;

-- 4. Kiểm chứng UAT-06: Tỉ lệ nhận/hủy hàng từng tài khoản (không gồm tài khoản đã xóa mềm)
SELECT
    u.UserId,
    u.FullName,
    u.Email,
    u.Role,
    SUM(CASE WHEN o.OrderStatus = N'Hoàn tất' THEN 1 ELSE 0 END) AS [DonHoanTat],
    SUM(CASE WHEN o.OrderStatus = N'Đã hủy' THEN 1 ELSE 0 END) AS [DonDaHuy],
    CASE
        WHEN SUM(CASE WHEN o.OrderStatus IN (N'Hoàn tất', N'Đã hủy') THEN 1 ELSE 0 END) = 0 THEN NULL
        ELSE CAST(ROUND(
            SUM(CASE WHEN o.OrderStatus = N'Đã hủy' THEN 1.0 ELSE 0.0 END) * 100.0 /
            SUM(CASE WHEN o.OrderStatus IN (N'Hoàn tất', N'Đã hủy') THEN 1 ELSE 0 END), 0
        ) AS INT)
    END AS [TiLeHuyPhanTram]
FROM dbo.Users u
LEFT JOIN dbo.Orders o ON o.UserId = u.UserId
WHERE u.IsDeleted = 0
GROUP BY u.UserId, u.FullName, u.Email, u.Role
ORDER BY u.UserId;
GO
