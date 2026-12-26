# Phác thảo Giao diện (UI/UX Wireframe & Design System) — `v3.0 Final`

Tài liệu mô tả cấu trúc giao diện đã chốt tương ứng với bản mẫu tương tác `phac-thao-giao-dien-mau-v3.html`, áp dụng cho 2 layout tách biệt hoàn toàn: **`_Layout.cshtml`** (Khách hàng — Editorial Gallery) và **`Areas/Admin/_AdminLayout.cshtml`** (Quản trị — Full-Width Workspace).

---

## 1. Hệ thống Màu sắc (Design Tokens)

### 1.1. Bảng màu gốc (5 màu Sage–Olive)
| Biến CSS | Mã HEX | Vai trò sử dụng |
| :--- | :--- | :--- |
| `--c-dark` | `#404E3B` | Nền Sidebar Admin, tiêu đề bảng dữ liệu (`thead`), nhấn độ tương phản cao |
| `--c-primary` | `#7B9669` | Nút hành động chính (Primary CTA), cột Doanh thu trên biểu đồ, thanh tỉ lệ nhận hàng |
| `--c-secondary` | `#6C8480` | Chỉ số phụ, thanh tiến độ hóa đơn điện tử (HĐĐT), badge trạng thái chờ xử lý |
| `--c-soft` | `#BAC8B1` | Badge nhẹ, viền nhấn mềm, trạng thái hover |
| `--c-bg` | `#E6E6E6` | Nền tổng thể (canvas) phân hệ Admin |

### 1.2. Tông Nâu & Warm Beige mở rộng (bổ sung theo v3.0)
| Biến CSS | Mã HEX | Vai trò sử dụng |
| :--- | :--- | :--- |
| `--c-brown` | `#8B6B4F` | Viền nhấn form nhập sản phẩm, nút Lưu/Nhập kho, cột Lợi nhuận gộp trên biểu đồ |
| `--c-brown-dark` | `#5E4634` | Giá bán nổi bật, nút nâu đậm, chữ nhấn trên nền sáng |
| `--c-brown-soft` | `#E5DBD0` | Badge nâu nhạt, đường viền ấm |
| `--c-beige-deep` | `#D6C2AE` | Viền panel mua hàng Editorial, nút nhấn trên thanh điều khiển |
| `--c-beige` | `#EFE8DD` | Nền panel chọn biến thể/mua hàng ở trang chi tiết & khung tóm tắt giỏ hàng |
| `--c-cream` | `#F8F5F0` | Nền tổng thể User Storefront |
| `--c-ink` | `#1C1B18` | Chữ chính (Serif/Sans) và nút CTA màu mực ở Storefront |

---

## 2. Phân hệ Khách hàng (User Storefront — `_Layout.cshtml`)

### 2.1. Header tối giản (dính trên cùng)
```text
+---------------------------------------------------------------------------------------------------+
|  SAGETECH (Curated Tech Gallery)     Bộ sưu tập   Điện thoại   Laptop   Phụ kiện   Đơn hàng      |
|                                                         [Tìm thiết bị...]   [Giỏ hàng (2)]        |
+---------------------------------------------------------------------------------------------------+
```

### 2.2. Trang chủ — Khu vực Full-Screen Spotlight Showcase
Mỗi sản phẩm tiêu biểu hiển thị trên nền pastel tự đổi theo `TintHex` của biến thể màu đang chọn:
```text
+---------------------------------------------------------------------------------------------------+
|  01 / 05  |  APPLE • ĐIỆN THOẠI • SKU IP16PM-256-TITAN          +-------------------------------+ |
|                                                                 |  [Apple Edition]              | |
|  iPhone 16 Pro Max                                              |                               | |
|  (Tiêu đề Serif lớn)                                            |      [Hình ảnh thiết bị]      | |
|                                                                 |                               | |
|  Chế tác từ khung Titan cấp hàng không vũ trụ cùng chip         |                  [Sẵn kho:12] | |
|  A18 Pro 3nm. Thiết kế tối giản tuyệt đối...                    +-------------------------------+ |
|  -------------------------------------------------------                                          |
|  MÀN HÌNH              CHIP                  CAMERA                                               |
|  6.9" OLED 120Hz       Apple A18 Pro         48MP + Tele 5x                                       |
|  -------------------------------------------------------                                          |
|  (256GB)*  (512GB)  (1TB)      ● Titan Sa Mạc  ○ Đen  ○ Tự nhiên                                  |
|                                                                                                   |
|  GIÁ NIÊM YẾT (Đã gồm VAT 10%)                                                                    |
|  32.990.000 ₫                         [ Thêm vào giỏ ]   [ Xem chi tiết ]                         |
|  -----------------------------------------------------------------------------------------------  |
|  [01 iPhone 16 Pro Max]*  [02 Galaxy S25 Ultra]  [03 MacBook Air M3] ...             [←]   [→]   |
+---------------------------------------------------------------------------------------------------+
```

### 2.3. Trang chủ — Lưới Gallery Danh mục bên dưới
```text
+---------------------------------------------------------------------------------------------------+
|  Danh mục thiết bị & phụ kiện           (Tất cả) (Apple) (Samsung) (ASUS) (Anker)  [Nổi bật v]    |
|  -----------------------------------------------------------------------------------------------  |
|  +-------------------------+    +-------------------------+    +-------------------------+        |
|  | [01]                    |    | [02]                    |    | [03]                    |        |
|  |     [Ảnh trên nền tint] |    |     [Ảnh trên nền tint] |    |     [Ảnh trên nền tint] |        |
|  |       [VAT 10% included]|    |       [VAT 10% included]|    |       [VAT 10% included]|        |
|  +-------------------------+    +-------------------------+    +-------------------------+        |
|  APPLE • ĐIỆN THOẠI             SAMSUNG • ĐIỆN THOẠI           APPLE • LAPTOP                     |
|  iPhone 16 Pro Max              Samsung Galaxy S25 Ultra       MacBook Air 13" M3                 |
|  32.990.000 ₫   Khám phá →      29.990.000 ₫   Khám phá →      31.990.000 ₫   Khám phá →          |
+---------------------------------------------------------------------------------------------------+
```

### 2.4. Trang Chi tiết Sản phẩm (Editorial Detail trên nền Warm Beige)
```text
+---------------------------------------------------------------------------------------------------+
|  ← Quay lại bộ sưu tập                                                                            |
|  +-------------------------------------------+   +---------------------------------------------+  |
|  |                                           |   |  (NỀN WARM BEIGE #EFE8DD)                   |  |
|  |         [Ảnh chính độ nét cao]            |   |  APPLE • ĐIỆN THOẠI                         |  |
|  |                               [SKU: ...]  |   |  iPhone 16 Pro Max                          |  |
|  +-------------------------------------------+   |  Mô tả câu chuyện thiết kế sản phẩm...      |  |
|  [Góc 01 Mặt trước]* [Góc 02 Camera] [Góc 03]    |                                             |  |
|                                                  |  CHỌN DUNG LƯỢNG & MÀU SẮC                  |  |
|  THÔNG SỐ KỸ THUẬT CHI TIẾT (Hairline table)     |  [● 256GB • Titan Sa Mạc     32.990.000 ₫]* |  |
|  Màn hình     | 6.9" Super Retina XDR 120Hz      |  [● 512GB • Titan Đen        38.990.000 ₫]  |  |
|  Chip         | Apple A18 Pro                    |  [● 1TB   • Titan Tự Nhiên   44.990.000 ₫]  |  |
|  RAM          | 8GB                              |  -----------------------------------------  |  |
|  Camera       | 48MP Fusion + Tele 5x / 12MP     |  32.990.000 ₫ (Đã gồm VAT 10%)              |  |
|  Pin & Sạc    | 4685 mAh, MagSafe 25W            |  Chưa thuế: 29.990.909 ₫ + VAT: 2.999.091 ₫ |  |
|  Hệ điều hành | iOS 18                           |  [       THÊM VÀO GIỎ HÀNG               ]  |  |
|  Kết nối      | 5G, eSIM, IP68                   |  [       MUA NGAY & THANH TOÁN           ]  |  |
|  +-------------------------------------------+   +---------------------------------------------+  |
+---------------------------------------------------------------------------------------------------+
```

### 2.5. Trang Giỏ hàng & Thanh toán (Checkout 1 trang)
```text
+---------------------------------------------------------------------------------------------------+
|  +-------------------------------------------+   +---------------------------------------------+  |
|  | THIẾT BỊ ĐÃ CHỌN (tăng/giảm SL theo SKU)  |   |  TÓM TẮT THANH TOÁN (Nền Warm Beige)        |  |
|  +-------------------------------------------+   |  Giá trị chưa VAT:          ... ₫           |  |
|  | THÔNG TIN GIAO NHẬN                       |   |  Thuế GTGT (đã gồm):        ... ₫           |  |
|  | [Họ tên]  [Số điện thoại]  [Địa chỉ]      |   |  Vận chuyển:                Miễn phí        |  |
|  | PHƯƠNG THỨC THANH TOÁN (Tối giản)         |   |  -----------------------------------------  |  |
|  | (●) COD (Tiền mặt khi nhận hàng)          |   |  TỔNG CỘNG:                 ... ₫           |  |
|  | ( ) Chuyển khoản ngân hàng (VietQR)       |   |  [      XÁC NHẬN ĐẶT HÀNG                ]  |  |
|  | [ ] Yêu cầu xuất hóa đơn GTGT công ty     |   |  *(Guest bấm nút → Mở modal Đăng nhập)*     |  |
|  +-------------------------------------------+   +---------------------------------------------+  |
+---------------------------------------------------------------------------------------------------+
```

---

## 3. Phân hệ Quản trị (Admin Workspace — `_AdminLayout.cshtml`)

### 3.1. Khung Layout chung (Sidebar cố định bên trái)
```text
+------------------------+--------------------------------------------------------------------------+
|  SAGETECH ADMIN        |                                                                          |
|  Quản trị toàn quyền   |                                                                          |
|  --------------------  |                     KHU VỰC NỘI DUNG RỘNG (100% WIDTH)                   |
|  TỔNG QUAN             |                     (Container-Fluid, Overflow-X Table)                  |
|  > Dashboard           |                                                                          |
|                        |                                                                          |
|  VẬN HÀNH BÁN HÀNG     |                                                                          |
|  > Lịch sử & Duyệt đơn |                                                                          |
|  > Sản phẩm & Biến thể |                                                                          |
|                        |                                                                          |
|  QUẢN TRỊ HỆ THỐNG     |                                                                          |
|  > Quản lý User & TK   |                                                                          |
|  > Kho & Audit Log     |                                                                          |
+------------------------+--------------------------------------------------------------------------+
```

### 3.2. Màn hình `Dashboard` (Đã đổi tên gọn)
```text
+---------------------------------------------------------------------------------------------------+
|  Dashboard                                   [Tháng 12/2026]* [Quý 4/2026] [Cả năm] [Xuất Excel] |
|  +------------------+  +------------------+  +------------------+  +------------------+           |
|  | TỔNG THU (GỒM)   |  | DT THUẦN (CHƯA)  |  | THUẾ GTGT ĐẦU RA |  | LỢI NHUẬN GỘP    |           |
|  | 468.140.000 ₫    |  | 428.500.000 ₫    |  | 39.640.000 ₫     |  | 98.555.000 ₫     |           |
|  +------------------+  +------------------+  +------------------+  +------------------+           |
|  +--------------------------------------------+  +---------------------------------------------+  |
|  | Biểu đồ cột đôi:                           |  | Cơ cấu Thuế suất & HĐĐT:                    |  |
|  | ■ Doanh thu thuần (#7B9669)                |  | VAT 10% (ĐT, Laptop)  [███████---] 68%      |  |
|  | ■ Lợi nhuận gộp   (#8B6B4F)                |  | VAT 8%  (Phụ kiện)    [███-------] 32%      |  |
|  +--------------------------------------------+  | Tỷ lệ xuất HĐĐT       [█████████-] 93%      |  |
|                                                  +---------------------------------------------+  |
|  [ Bảng kê bán ra: Mã đơn | Khách/MST | Tổng thu | DT chưa VAT | Thuế GTGT | COGS | Trạng thái ]  |
+---------------------------------------------------------------------------------------------------+
```

### 3.3. Màn hình `Sản phẩm & Biến thể SKU` (Form nhập ở trên + Bảng rộng 100%)
```text
+---------------------------------------------------------------------------------------------------+
|  Sản phẩm & Biến thể SKU                                             [▲ Thu gọn form nhập]        |
|  +---------------------------------------------------------------------------------------------+  |
|  | + Nhập thông tin sản phẩm & biến thể mới (Full-width, Collapsible)                          |  |
|  | +---------------+  1. Thông tin chung & Editorial Story:                                    |  |
|  | | [Preview ảnh] |  [Danh mục] [Hãng] [Tên sản phẩm] [Mã SKU biến thể]                       |  |
|  | | [Tải ảnh...]  |  [Mô tả ngắn Editorial Story...........] [Bảo hành] [VAT 10%/8%]          |  |
|  | | [Dán URL...]  |  2. Thông số kỹ thuật Điện thoại:                                         |  |
|  | +---------------+  [Màn hình] [Chip CPU] [RAM] [Dung lượng ROM]                             |  |
|  |                    [Camera Sau/Trước] [Pin & Sạc] [Hệ điều hành] [SIM / 5G / IP68]          |  |
|  |                    3. Biến thể Màu sắc, Giá & Nhập kho:                                     |  |
|  |                    [Tên màu] [Color Picker #8B6B4F] [Giá vốn] [Giá bán gồm VAT]             |  |
|  |                    [SL nhập kho: 10]                      [Làm mới] [+ Lưu & Đẩy Storefront]|  |
|  +---------------------------------------------------------------------------------------------+  |
|  [Danh mục: Tất cả v]   [Tìm tên sản phẩm, mã SKU, hãng...]                           [N biến thể]|
|  +---------------------------------------------------------------------------------------------+  |
|  | Ảnh | SKU | Tên SP | Hãng/Loại | Màn & Chip | RAM/Cam/Pin | ROM | Màu | Vốn | Bán | VAT|Tồn|Xóa|
|  +---------------------------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------------------------+
```

### 3.4. Màn hình `Lịch sử & Duyệt đơn hàng`
```text
+---------------------------------------------------------------------------------------------------+
|  Lịch sử & Duyệt đơn hàng                                                   [Hiển thị 5/5 đơn]    |
|  [Tìm theo: Tất cả / Tên / Mã / SP v | Nhập từ khóa...] [Thời gian: Mới nhất v] [Trạng thái v]    |
|  +---------------------------------------------------------------------------------------------+  |
|  | Mã đơn & Giờ | Khách hàng | Sản phẩm (SKU) | Tổng tiền | PTTT | Trạng thái | HĐ VAT | Thao tác |
|  | ...          | ...        | ...            | ...       | ...  | ...        | ...    | [Duyệt][Hủy]
|  +---------------------------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------------------------+
```

### 3.5. Màn hình `Quản lý User & Tài khoản`
```text
+---------------------------------------------------------------------------------------------------+
|  Quản lý User & Tài khoản                           [Tìm tên, email, SĐT...]   [+ Tạo tài khoản]  |
|  +---------------------------------------------------------------------------------------------+  |
|  | ID | Họ tên & Email | SĐT | Quyền | Tỉ lệ nhận hàng | Tỉ lệ hủy hàng | Chi tiêu | TT | Thao tác|
|  | #2 | Minh Quân      | ... | User  | [█████████-]90% | [█---------]10%| 72.45M   | OK | [Khóa][Xóa]
|  | #5 | Phạm Văn Hủy   | ... | User  | [██--------]20% | [████████--]80%|  0.99M   |Khóa| [Mở] [Xóa]
|  +---------------------------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------------------------+
```
*(Nhấn **Xóa** mở hộp thoại xác nhận; chặn khóa/xóa tài khoản Super Admin; áp dụng xóa mềm để bảo toàn hóa đơn cũ).*
