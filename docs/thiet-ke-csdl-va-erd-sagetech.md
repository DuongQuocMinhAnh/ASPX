# Thiết kế Cơ sở dữ liệu & Sơ đồ ERD — SageTech (`SageTechDB`)

> **Tài liệu báo cáo đồ án** — Nhánh `minhanh` (Model & Database — Entity Framework 6 Code First)
> **Hệ quản trị CSDL:** Microsoft SQL Server (`.\SQLEXPRESS`, `MSSQL16`)
> **Ngày đối chiếu CSDL thực tế:** 02/01/2027
> **File backup dự phòng:** [SageTechDB_20270102.bak](file:///C:/Users/Duong%20Quoc%20Minh%20Anh/ASPX/docs/backup/SageTechDB_20270102.bak) & [SageTechDB_schema_20270102.sql](file:///C:/Users/Duong%20Quoc%20Minh%20Anh/ASPX/docs/backup/SageTechDB_schema_20270102.sql)

---

## 1. Sơ đồ Thực thể – Liên kết (ERD)

Toàn bộ quan hệ khóa ngoại đều cấu hình **`ON DELETE NO ACTION`** (tắt Cascade Delete trong `SageTechDbContext.OnModelCreating`) để bảo toàn chứng từ kế toán, lịch sử đơn hàng và sổ kho.

```mermaid
erDiagram
    CATEGORIES ||--o{ PRODUCTS : "chứa (1-N)"
    BRANDS ||--o{ PRODUCTS : "sản xuất (1-N)"
    PRODUCTS ||--o{ PRODUCT_VARIANTS : "có biến thể SKU (1-N)"
    USERS ||--o{ ORDERS : "đặt hàng (1-N)"
    ORDERS ||--o{ ORDER_DETAILS : "gồm chi tiết (1-N)"
    PRODUCT_VARIANTS ||--o{ ORDER_DETAILS : "được bán trong (1-N)"
    PRODUCT_VARIANTS ||--o{ INVENTORY_TRANSACTIONS : "biến động kho (1-N)"
    USERS ||--o{ INVENTORY_TRANSACTIONS : "Admin lập phiếu (1-N)"
    USERS ||--o{ AUDIT_LOGS : "Admin thao tác (1-N)"

    CATEGORIES {
        int CategoryId PK
        nvarchar Name
        nvarchar Slug UK
        bit IsActive
    }

    BRANDS {
        int BrandId PK
        nvarchar BrandName
        bit IsActive
    }

    PRODUCTS {
        int ProductId PK
        nvarchar ProductName
        nvarchar Slug UK
        int CategoryId FK
        int BrandId FK
        nvarchar ShortStory
        nvarchar SpecsJson
        decimal VatRate
        nvarchar WarrantyText
        nvarchar TintHex
        nvarchar DefaultImageUrl
        bit IsActive
    }

    PRODUCT_VARIANTS {
        int VariantId PK
        int ProductId FK
        nvarchar SKU UK
        nvarchar Capacity
        nvarchar ColorName
        nvarchar ColorHex
        nvarchar TintHex
        decimal CostPrice
        decimal SalePriceInclVat
        int StockQty
        nvarchar ImageUrl
        bit IsActive
    }

    USERS {
        int UserId PK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar Phone
        nvarchar Role
        bit IsActive
        bit IsDeleted
        datetime CreatedAt
        datetime DeletedAt
    }

    ORDERS {
        int OrderId PK
        nvarchar OrderCode UK
        datetime CreatedAt
        int UserId FK
        nvarchar CustomerName
        nvarchar Phone
        nvarchar Address
        decimal TotalBeforeVat
        decimal TotalVat
        decimal DiscountAmount
        decimal GrandTotal
        nvarchar PaymentMethod
        nvarchar OrderStatus
        nvarchar PaymentStatus
        bit RequireVatInvoice
        nvarchar TaxCode
        nvarchar CompanyName
        nvarchar InvoiceEmail
        nvarchar InvoiceNo
    }

    ORDER_DETAILS {
        int OrderDetailId PK
        int OrderId FK
        int VariantId FK
        nvarchar SkuSnapshot
        nvarchar ProductNameSnapshot
        int Quantity
        decimal UnitPriceInclVatAtSale
        decimal CostPriceAtSale
        decimal VatRateAtSale
    }

    INVENTORY_TRANSACTIONS {
        int TransId PK
        int VariantId FK
        int CreatedByAdminId FK
        nvarchar Type
        int Quantity
        decimal UnitCost
        nvarchar ReferenceCode
        datetime CreatedAt
    }

    AUDIT_LOGS {
        int LogId PK
        int AdminUserId FK
        nvarchar Module
        nvarchar Action
        nvarchar Detail
        datetime CreatedAt
    }
```

---

## 2. Tổng quan 9 bảng cốt lõi (đối chiếu CSDL thực tế)

| STT | Tên bảng | Nhóm nghiệp vụ | Vai trò chính | Số bản ghi thực tế |
| :---: | :--- | :--- | :--- | :---: |
| 1 | `Categories` | Danh mục & SP | Phân loại sản phẩm (Điện thoại, Laptop, Phụ kiện) | 3 |
| 2 | `Brands` | Danh mục & SP | Thương hiệu (Apple, Samsung, Dell, Anker, Logitech...) | 7 |
| 3 | `Products` | Danh mục & SP | Sản phẩm gốc, câu chuyện thiết kế, thông số JSON & thuế suất VAT | 5 |
| 4 | `ProductVariants` | Danh mục & SP | Biến thể SKU theo Dung lượng × Màu sắc, giá vốn, giá bán gồm VAT & tồn kho | 6 |
| 5 | `Users` | Người dùng & Truy vết | Tài khoản Admin/User, hỗ trợ khóa (`IsActive`) và xóa mềm (`IsDeleted`) | 3 |
| 6 | `Orders` | Đơn hàng & Kế toán | Đơn hàng, tổng hợp VAT ngược, thanh toán COD/VietQR & thông tin HĐĐT | 23 |
| 7 | `OrderDetails` | Đơn hàng & Kế toán | Chi tiết đơn kèm snapshot SKU, tên SP, giá bán, giá vốn & VAT tại thời điểm bán | 31 |
| 8 | `InventoryTransactions` | Người dùng & Truy vết | Sổ kho ghi nhận `IMPORT` / `EXPORT` / `RETURN` | 27 |
| 9 | `AuditLogs` | Người dùng & Truy vết | Nhật ký thao tác nhạy cảm của Admin | 3 |

---

## 3. Đặc tả chi tiết từng bảng

### 3.1. Bảng `Categories`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `CategoryId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã danh mục |
| `Name` | `nvarchar(100)` | NO | Required | Tên danh mục |
| `Slug` | `nvarchar(120)` | NO | **UK** (`IX_Categories_Slug`) | Mã đường dẫn duy nhất |
| `IsActive` | `bit` | NO | — | Trạng thái hiển thị |

### 3.2. Bảng `Brands`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `BrandId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã thương hiệu |
| `BrandName` | `nvarchar(100)` | NO | Required | Tên thương hiệu |
| `IsActive` | `bit` | NO | — | Trạng thái hiển thị |

### 3.3. Bảng `Products`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `ProductId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã sản phẩm gốc |
| `ProductName` | `nvarchar(200)` | NO | Required | Tên sản phẩm |
| `Slug` | `nvarchar(220)` | NO | **UK** (`IX_Products_Slug`) | Đường dẫn thân thiện duy nhất |
| `CategoryId` | `int` | NO | **FK** → `Categories.CategoryId` | Danh mục sản phẩm |
| `BrandId` | `int` | NO | **FK** → `Brands.BrandId` | Thương hiệu |
| `ShortStory` | `nvarchar(1000)` | YES | — | Mô tả ngắn (Editorial Story) |
| `SpecsJson` | `nvarchar(max)` | YES | — | Chuỗi JSON thông số kỹ thuật |
| `VatRate` | `decimal(5,2)` | NO | Range `0–100` | Thuế suất GTGT (`10.00` hoặc `8.00`) |
| `WarrantyText` | `nvarchar(100)` | YES | — | Thông tin bảo hành |
| `TintHex` | `nvarchar(20)` | YES | Regex HEX | Màu nền Spotlight mặc định |
| `DefaultImageUrl` | `nvarchar(500)` | YES | — | Ảnh đại diện sản phẩm |
| `IsActive` | `bit` | NO | — | Đang kinh doanh |

### 3.4. Bảng `ProductVariants`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `VariantId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã biến thể |
| `ProductId` | `int` | NO | **FK** → `Products.ProductId` | Sản phẩm gốc |
| `SKU` | `nvarchar(60)` | NO | **UK** (`IX_ProductVariants_SKU`) | Mã SKU duy nhất |
| `Capacity` | `nvarchar(50)` | YES | — | Dung lượng / cấu hình |
| `ColorName` | `nvarchar(50)` | YES | — | Tên màu sắc |
| `ColorHex` | `nvarchar(20)` | YES | Regex HEX | Mã màu chấm chọn |
| `TintHex` | `nvarchar(20)` | YES | Regex HEX | Màu nền pastel theo biến thể |
| `CostPrice` | `decimal(18,2)` | NO | Range `≥ 0` | Giá vốn nhập kho |
| `SalePriceInclVat` | `decimal(18,2)` | NO | Range `≥ 1` | Giá bán niêm yết đã gồm VAT |
| `StockQty` | `int` | NO | Range `≥ 0` | Số lượng tồn kho hiện tại |
| `ImageUrl` | `nvarchar(500)` | YES | — | Ảnh riêng cho biến thể màu |
| `IsActive` | `bit` | NO | — | Đang kinh doanh |

### 3.5. Bảng `Users`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `UserId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã tài khoản |
| `FullName` | `nvarchar(120)` | NO | Required | Họ và tên |
| `Email` | `nvarchar(150)` | NO | **UK** (`IX_Users_Email`) | Email đăng nhập duy nhất |
| `PasswordHash` | `nvarchar(255)` | NO | Required | Mật khẩu băm PBKDF2 kèm salt |
| `Phone` | `nvarchar(15)` | YES | Regex SĐT 10 số VN | Số điện thoại |
| `Role` | `nvarchar(20)` | NO | Required | Vai trò (`User`, `Admin`, `SuperAdmin`) |
| `IsActive` | `bit` | NO | — | `1`: hoạt động, `0`: bị khóa |
| `IsDeleted` | `bit` | NO | — | Cờ xóa mềm (`1`: đã xóa) |
| `CreatedAt` | `datetime` | NO | — | Thời điểm tạo tài khoản |
| `DeletedAt` | `datetime` | YES | — | Thời điểm xóa mềm |

### 3.6. Bảng `Orders`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `OrderId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã đơn hàng nội bộ |
| `OrderCode` | `nvarchar(40)` | NO | **UK** (`IX_Orders_OrderCode`) | Mã đơn hiển thị duy nhất |
| `CreatedAt` | `datetime` | NO | — | Thời điểm đặt hàng |
| `UserId` | `int` | NO | **FK** → `Users.UserId` | Người đặt hàng |
| `CustomerName` | `nvarchar(120)` | NO | Required | Họ tên người nhận |
| `Phone` | `nvarchar(15)` | NO | Regex SĐT 10 số VN | Số điện thoại nhận hàng |
| `Address` | `nvarchar(300)` | NO | Required | Địa chỉ giao hàng |
| `TotalBeforeVat` | `decimal(18,2)` | NO | Range `≥ 0` | Tổng doanh thu trước thuế |
| `TotalVat` | `decimal(18,2)` | NO | Range `≥ 0` | Tổng tiền thuế GTGT |
| `DiscountAmount` | `decimal(18,2)` | NO | Range `≥ 0` | Giảm giá |
| `GrandTotal` | `decimal(18,2)` | NO | Range `≥ 0` | Tổng tiền thanh toán |
| `PaymentMethod` | `nvarchar(30)` | NO | Required | `COD` hoặc `VietQR` |
| `OrderStatus` | `nvarchar(40)` | NO | Required | `Chờ xác nhận` / `Đang giao` / `Hoàn tất` / `Đã hủy` |
| `PaymentStatus` | `nvarchar(40)` | NO | Required | `Chưa thanh toán` / `Đã thanh toán` |
| `RequireVatInvoice` | `bit` | NO | — | Yêu cầu xuất HĐĐT công ty |
| `TaxCode` | `nvarchar(20)` | YES | Regex 10 hoặc 13 số | Mã số thuế doanh nghiệp |
| `CompanyName` | `nvarchar(200)` | YES | — | Tên doanh nghiệp |
| `InvoiceEmail` | `nvarchar(150)` | YES | EmailAddress | Email nhận HĐĐT |
| `InvoiceNo` | `nvarchar(60)` | YES | — | Số hóa đơn điện tử đã phát hành |

### 3.7. Bảng `OrderDetails`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `OrderDetailId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã dòng chi tiết |
| `OrderId` | `int` | NO | **FK** → `Orders.OrderId` | Đơn hàng |
| `VariantId` | `int` | NO | **FK** → `ProductVariants.VariantId` | Biến thể đã mua |
| `SkuSnapshot` | `nvarchar(60)` | NO | Required | Snapshot mã SKU tại lúc bán |
| `ProductNameSnapshot` | `nvarchar(220)` | NO | Required | Snapshot tên SP + cấu hình/màu |
| `Quantity` | `int` | NO | Range `≥ 1` | Số lượng mua |
| `UnitPriceInclVatAtSale` | `decimal(18,2)` | NO | Range `≥ 0` | Snapshot đơn giá gồm VAT |
| `CostPriceAtSale` | `decimal(18,2)` | NO | Range `≥ 0` | Snapshot giá vốn |
| `VatRateAtSale` | `decimal(5,2)` | NO | Range `0–100` | Snapshot thuế suất VAT (%) |

### 3.8. Bảng `InventoryTransactions`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `TransId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã giao dịch kho |
| `VariantId` | `int` | NO | **FK** → `ProductVariants.VariantId` | Biến thể biến động |
| `CreatedByAdminId` | `int` | NO | **FK** → `Users.UserId` | Admin thực hiện |
| `Type` | `nvarchar(30)` | NO | Required | `IMPORT` / `EXPORT` / `RETURN` |
| `Quantity` | `int` | NO | Range `≥ 1` | Số lượng biến động |
| `UnitCost` | `decimal(18,2)` | NO | Range `≥ 0` | Đơn giá vốn |
| `ReferenceCode` | `nvarchar(60)` | YES | — | Mã tham chiếu (mã đơn / phiếu) |
| `CreatedAt` | `datetime` | NO | — | Thời điểm ghi sổ |

### 3.9. Bảng `AuditLogs`
| Cột | Kiểu dữ liệu | Null | Ràng buộc | Mô tả |
| :--- | :--- | :---: | :--- | :--- |
| `LogId` | `int` | NO | **PK**, `IDENTITY(1,1)` | Mã nhật ký |
| `AdminUserId` | `int` | NO | **FK** → `Users.UserId` | Admin thực hiện |
| `Module` | `nvarchar(60)` | NO | Required | Phân hệ (`Orders`, `Products`, `Users`, `Inventory`) |
| `Action` | `nvarchar(100)` | NO | Required | Hành động cụ thể |
| `Detail` | `nvarchar(1000)` | YES | — | Chi tiết thay đổi |
| `CreatedAt` | `datetime` | NO | — | Thời điểm ghi nhận |

---

## 4. Danh sách Ràng buộc Khóa ngoại (9 FK) & Chỉ mục Duy nhất (5 Unique Index)

### 4.1. Khóa ngoại (tất cả `ON DELETE NO ACTION`)
| Tên ràng buộc | Bảng con | Cột FK | Bảng cha | Cột PK | Hành vi khi xóa |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `FK_Products_Categories` | `Products` | `CategoryId` | `Categories` | `CategoryId` | `NO_ACTION` |
| `FK_Products_Brands` | `Products` | `BrandId` | `Brands` | `BrandId` | `NO_ACTION` |
| `FK_ProductVariants_Products` | `ProductVariants` | `ProductId` | `Products` | `ProductId` | `NO_ACTION` |
| `FK_Orders_Users` | `Orders` | `UserId` | `Users` | `UserId` | `NO_ACTION` |
| `FK_OrderDetails_Orders` | `OrderDetails` | `OrderId` | `Orders` | `OrderId` | `NO_ACTION` |
| `FK_OrderDetails_ProductVariants` | `OrderDetails` | `VariantId` | `ProductVariants` | `VariantId` | `NO_ACTION` |
| `FK_InventoryTransactions_ProductVariants` | `InventoryTransactions` | `VariantId` | `ProductVariants` | `VariantId` | `NO_ACTION` |
| `FK_InventoryTransactions_Users` | `InventoryTransactions` | `CreatedByAdminId` | `Users` | `UserId` | `NO_ACTION` |
| `FK_AuditLogs_Users` | `AuditLogs` | `AdminUserId` | `Users` | `UserId` | `NO_ACTION` |

### 4.2. Chỉ mục Duy nhất (Unique Index)
| Bảng | Tên Index | Cột |
| :--- | :--- | :--- |
| `Categories` | `IX_Categories_Slug` | `Slug` |
| `Products` | `IX_Products_Slug` | `Slug` |
| `ProductVariants` | `IX_ProductVariants_SKU` | `SKU` |
| `Users` | `IX_Users_Email` | `Email` |
| `Orders` | `IX_Orders_OrderCode` | `OrderCode` |

---

## 5. Kết quả kiểm chứng dữ liệu thực tế (T7 — 02/01/2027)

- **Kiểm tra dữ liệu sạch** (`docs/don-dep-va-kiem-tra-t6-sagetechdb.sql` chạy với UTF-8):
  - Đơn hàng không có chi tiết: `0` dòng
  - Biến thể giá/tồn âm: `0` dòng
  - Thuế suất VAT bất thường: `0` dòng
  - Tài khoản/sản phẩm nghi ngờ test rác: `0` dòng
  - Đơn `Hoàn tất` lệch công thức `GrandTotal = TotalBeforeVat + TotalVat - DiscountAmount`: `0` dòng
- **Kiểm chứng UAT-03 (VAT & Lãi gộp):** Đơn `ST-202612-001` (`IP16PM-256-TITAN`, SL `1`, `Hoàn tất`):
  - Tổng thu gồm VAT: `32.990.000 ₫`
  - Doanh thu chưa VAT: `29.990.909 ₫`
  - Tiền thuế GTGT (10%): `2.999.091 ₫`
  - Giá vốn (`CostPriceAtSale`): `27.400.000 ₫`
  - Lợi nhuận gộp: `2.590.909 ₫` *(khớp chính xác)*
- **Kiểm chứng UAT-06 (Tỉ lệ nhận/hủy User):**
  - `minhquan@gmail.com`: `15` hoàn tất / `1` đã hủy (`94%` / `6%`)
  - `phamvanhuy@gmail.com`: `1` hoàn tất / `4` đã hủy (`20%` nhận / `80%` hủy ≥ `40%` — cảnh báo đỏ)
- **Phân bố trạng thái 23 đơn hàng:** `16` Hoàn tất, `5` Đã hủy, `1` Đang giao, `1` Chờ xác nhận.
