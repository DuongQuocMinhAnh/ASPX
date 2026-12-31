/*
 * Rà soát & kiểm tra dữ liệu sạch T6 (01/01/2027) — SageTechDB
 * Nhánh: minhanh (Model & Database)
 * Mục tiêu:
 *   1. Kiểm tra số lượng bản ghi trên đủ 9 bảng cốt lõi.
 *   2. Phát hiện dữ liệu test/rác, đơn hàng rỗng, giá/tồn âm, hoặc thuế suất bất thường.
 *   3. Kiểm chứng số liệu nền cho UAT-03 (VAT & lãi gộp) và UAT-06 (tỉ lệ nhận/hủy).
 *
 * Lưu ý: Script CHỈ ĐỌC (an toàn khi chạy nhiều lần, không xóa dữ liệu ngoài ý muốn).
 */

USE [SageTechDB];
GO

SET NOCOUNT ON;

-- 1. Tổng quan số lượng bản ghi của 9 bảng cốt lõi
SELECT N'Users' AS Bang, COUNT(*) AS SoBanGhi FROM dbo.Users
UNION ALL SELECT N'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT N'Brands', COUNT(*) FROM dbo.Brands
UNION ALL SELECT N'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT N'ProductVariants', COUNT(*) FROM dbo.ProductVariants
UNION ALL SELECT N'Orders', COUNT(*) FROM dbo.Orders
UNION ALL SELECT N'OrderDetails', COUNT(*) FROM dbo.OrderDetails
UNION ALL SELECT N'InventoryTransactions', COUNT(*) FROM dbo.InventoryTransactions
UNION ALL SELECT N'AuditLogs', COUNT(*) FROM dbo.AuditLogs;
GO

-- 2. Kiểm tra dữ liệu bất thường / rác (kỳ vọng: tất cả trả về 0 dòng)
SELECT N'DonHangKhongCoChiTiet' AS LoaiKiemTra, o.OrderId, o.OrderCode
FROM dbo.Orders o
LEFT JOIN dbo.OrderDetails od ON od.OrderId = o.OrderId
WHERE od.OrderDetailId IS NULL;

SELECT N'BienTheGiaHoacTonAm' AS LoaiKiemTra, VariantId, SKU, CostPrice, SalePriceInclVat, StockQty
FROM dbo.ProductVariants
WHERE CostPrice < 0 OR SalePriceInclVat <= 0 OR StockQty < 0;

SELECT N'SanPhamVatKhongHopLe' AS LoaiKiemTra, ProductId, ProductName, VatRate
FROM dbo.Products
WHERE VatRate < 0 OR VatRate > 100;

SELECT N'TaiKhoanNghiNgoTest' AS LoaiKiemTra, UserId, FullName, Email, Role, IsActive, IsDeleted
FROM dbo.Users
WHERE Email LIKE N'%test%'
   OR Email LIKE N'%demo%'
   OR Email LIKE N'%tmp%'
   OR FullName LIKE N'%test%'
   OR FullName LIKE N'%rác%';

SELECT N'SanPhamNghiNgoTest' AS LoaiKiemTra, ProductId, ProductName, Slug
FROM dbo.Products
WHERE ProductName LIKE N'%test%'
   OR ProductName LIKE N'%demo%'
   OR ProductName LIKE N'%rác%';
GO

-- 3. Kiểm chứng UAT-03: Các đơn Hoàn tất có tổng tiền khớp TotalBeforeVat + TotalVat - DiscountAmount
SELECT
    OrderCode,
    TotalBeforeVat,
    TotalVat,
    DiscountAmount,
    GrandTotal,
    (TotalBeforeVat + TotalVat - DiscountAmount) AS TinhLaiGrandTotal,
    CASE
        WHEN GrandTotal = (TotalBeforeVat + TotalVat - DiscountAmount) THEN N'OK'
        ELSE N'LECH_SO_LIEU'
    END AS TrangThaiKiemTra
FROM dbo.Orders
WHERE OrderStatus = N'Hoàn tất'
  AND GrandTotal <> (TotalBeforeVat + TotalVat - DiscountAmount);
GO

-- 4. Kiểm chứng UAT-06: Tài khoản đang hoạt động kèm tỉ lệ nhận/hủy
SELECT
    u.UserId,
    u.Email,
    u.Role,
    u.IsActive,
    SUM(CASE WHEN o.OrderStatus = N'Hoàn tất' THEN 1 ELSE 0 END) AS DonHoanTat,
    SUM(CASE WHEN o.OrderStatus = N'Đã hủy' THEN 1 ELSE 0 END) AS DonDaHuy
FROM dbo.Users u
LEFT JOIN dbo.Orders o ON o.UserId = u.UserId
WHERE u.IsDeleted = 0
GROUP BY u.UserId, u.Email, u.Role, u.IsActive
ORDER BY u.UserId;
GO

/*
-- Mẫu dọn dữ liệu test rác (chỉ bỏ comment nếu phát hiện dòng rác thực tế khi kiểm thử):
-- DELETE FROM dbo.OrderDetails WHERE OrderId IN (SELECT OrderId FROM dbo.Orders WHERE OrderCode LIKE N'TEST-%');
-- DELETE FROM dbo.Orders WHERE OrderCode LIKE N'TEST-%';
*/
