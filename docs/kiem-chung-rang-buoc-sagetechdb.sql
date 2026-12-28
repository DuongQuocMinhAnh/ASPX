-- Script kiem chung rang buoc du lieu SageTechDB (Nhiem vu Thu 2 - 28/12/2026)
-- Chay tren SSMS hoac sqlcmd sau khi EF6 Code First da sinh Database SageTechDB

USE SageTechDB;
GO

-- 1. Kiem tra toan bo khoa ngoai (Foreign Keys) va quy tac ON DELETE
-- Ky vong: 9 khoa ngoai, tat ca deu la NO_ACTION (da tat cascade delete)
SELECT
    fk.name AS FK_Name,
    tp.name AS ChildTable,
    cp.name AS ChildColumn,
    tr.name AS ParentTable,
    cr.name AS ParentColumn,
    fk.delete_referential_action_desc AS OnDelete
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
JOIN sys.tables tp ON fkc.parent_object_id = tp.object_id
JOIN sys.columns cp ON fkc.parent_object_id = cp.object_id AND fkc.parent_column_id = cp.column_id
JOIN sys.tables tr ON fkc.referenced_object_id = tr.object_id
JOIN sys.columns cr ON fkc.referenced_object_id = cr.object_id AND fkc.referenced_column_id = cr.column_id
ORDER BY tp.name, fk.name;
GO

-- 2. Kiem tra kieu decimal(18, 2) cho tien te va decimal(5, 2) cho thue suat
-- Ky vong: 11 cot (9 cot precision=18, scale=2; 2 cot precision=5, scale=2)
SELECT
    t.name AS TableName,
    c.name AS ColumnName,
    ty.name AS DataType,
    c.precision AS Precision,
    c.scale AS Scale
FROM sys.columns c
JOIN sys.tables t ON c.object_id = t.object_id
JOIN sys.types ty ON c.user_type_id = ty.user_type_id
WHERE ty.name = 'decimal'
ORDER BY t.name, c.name;
GO

-- 3. Kiem tra Unique Index
-- Ky vong: IX_ProductVariants_SKU, IX_Users_Email, IX_Orders_OrderCode (is_unique = 1)
SELECT
    t.name AS TableName,
    i.name AS IndexName,
    c.name AS ColumnName,
    i.is_unique AS IsUnique
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
JOIN sys.tables t ON i.object_id = t.object_id
WHERE i.is_unique = 1
  AND i.is_primary_key = 0
ORDER BY t.name, i.name;
GO
