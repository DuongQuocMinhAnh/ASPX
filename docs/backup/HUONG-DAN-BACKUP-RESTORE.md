# Hướng dẫn Sao lưu & Phục hồi CSDL `SageTechDB`

Tài liệu dự phòng khi mang dự án sang máy khác để kiểm thử UAT / bảo vệ đồ án.

## 1. Các file dự phòng
| File | Nội dung | Dung lượng |
| :--- | :--- | :--- |
| `docs/backup/SageTechDB_20270102.bak` | Full backup SQL Server (`SageTechDB`, gồm cả schema & toàn bộ dữ liệu mẫu đã kiểm chứng sạch T6). | ~5.8 MB |
| `docs/backup/SageTechDB_schema_20270102.sql` | Script DDL tạo 9 bảng, 9 khóa ngoại (`NO ACTION`) và 5 Unique Index. | Nhẹ, tương thích đa phiên bản |

## 2. Cách 1 — Khôi phục từ `.bak` (Khuyến nghị khi demo)
1. Copy file `SageTechDB_20270102.bak` vào thư mục SQL Server có quyền đọc (ví dụ `C:\Users\Public\SageTechDB_20270102.bak`).
2. Chạy lệnh (SSMS hoặc PowerShell):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -Q "RESTORE DATABASE [SageTechDB] FROM DISK = N'C:\Users\Public\SageTechDB_20270102.bak' WITH REPLACE;"
```

*(Nếu máy khác dùng tên file `.mdf`/`.ldf` hoặc thư mục Data khác, mở SSMS → chuột phải **Databases** → **Restore Database...** → chọn **Device** → chọn file `.bak` → tick **Relocate all files to folder**.)*

## 3. Cách 2 — Dùng EF Code First tự sinh dữ liệu mẫu
Nếu máy khác dùng phiên bản SQL Server cũ hơn hoặc muốn tạo sạch từ đầu:
1. Chỉnh `connectionStrings["SageTech"]` trong `BaocaoASPX/Web.config` theo tên instance SQL Server trên máy đó.
2. Chạy ứng dụng — `SageTechDbInitializer` trong `Global.asax.cs` sẽ tự tạo database `SageTechDB` và seed toàn bộ dữ liệu mẫu (gồm đơn hàng trải đều Q1–Q4/2026 và dữ liệu UAT-03, UAT-06).
3. Nếu chỉ muốn tạo schema thủ công không qua EF, chạy script `docs/backup/SageTechDB_schema_20270102.sql`.

## 4. Kiểm tra sau khi khôi phục
```powershell
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i "docs\don-dep-va-kiem-tra-t6-sagetechdb.sql" -W
```
*(Kỳ vọng: 0 dòng lỗi ở tất cả 5 mục kiểm tra bất thường.)*
