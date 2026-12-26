# Đặc tả Yêu cầu Hệ thống & User Stories — Website Bán Hàng Công Nghệ & Phụ Kiện (`v3.0 Final`)

- **Tên dự án:** Website bán hàng công nghệ và phụ kiện (*SageTech — Curated Tech Gallery*)
- **Kiến trúc kỹ thuật:** ASP.NET MVC + Entity Framework (Code First) + LINQ to Entities + SQL Server
- **Trạng thái:** Bản chốt chính thức (`v3.0 Final Baseline`)
- **Ngày chốt:** 23/12/2026

---

## 1. Tổng quan 6 Quyết định Nghiệp vụ Đã Chốt

1. **Mặt hàng & Biến thể (chuẩn Thế Giới Di Động):** Tập trung Điện thoại (đa hãng), Laptop (đa hãng) và Phụ kiện ĐT/Laptop. Tách sản phẩm gốc (`Products`) và biến thể SKU (`ProductVariants`) theo **Dung lượng/Cấu hình × Màu sắc** với mã SKU, giá vốn, giá bán và tồn kho riêng.
2. **Mô hình thuế & Giá bán:** Doanh nghiệp kê khai thuế GTGT khấu trừ. Giá niêm yết trên website là **giá đã bao gồm VAT** (cấu hình mẫu 10% cho ĐT/Laptop, 8% cho Phụ kiện). Hệ thống tự động **bóc tách VAT ngược** cho Dashboard và sổ kế toán.
3. **Phương thức thanh toán tối giản:** Hỗ trợ **COD** (tiền mặt khi nhận hàng) và **VietQR** (chuyển khoản kèm nội dung mã đơn).
4. **Quy định khách vãng lai (Auth Gate):** Guest được xem hàng, đổi biến thể và thêm giỏ tạm trong `Session["Cart"]`. **Bắt buộc đăng nhập/đăng ký tài khoản** khi nhấn thanh toán.
5. **Phân quyền Admin toàn quyền:** Hệ thống có 2 vai trò chính là `User` và `Admin` (2 giao diện độc lập). Admin nắm toàn quyền: Dashboard, Lịch sử & duyệt đơn hàng, Sản phẩm/SKU, Quản lý User/Tài khoản, Sổ kho & Audit Log.
6. **Chốt giao diện `v3.0`:** Storefront theo phong cách Editorial Full-Screen Showcase & Warm Beige; Admin dùng bảng sản phẩm full-width 100% kèm form nhập liệu thu gọn đặt phía trên.

---

## 2. Danh sách User Stories theo Vai trò

### 2.1. Phân hệ Khách vãng lai (Guest)

| Mã US | User Story | Tiêu chí chấp nhận (Acceptance Criteria) |
| :--- | :--- | :--- |
| **US-G01** | Là một **khách vãng lai**, tôi muốn xem các sản phẩm nổi bật ở khu vực toàn màn hình (Spotlight) và chuyển qua lại giữa các thiết bị để nắm nhanh câu chuyện và thông số chính trước khi xem giá. | - Nền khu vực Spotlight đổi màu pastel (`TintHex`) theo từng sản phẩm và biến thể màu.<br>- Thứ tự hiển thị: Số thứ tự (`01/05`) → Tên (Serif) → Mô tả (*ShortStory*) → 3 thông số chính → Chọn Dung lượng/Màu → Giá gồm VAT → CTA.<br>- Có nút `← / →` và thanh chuyển nhanh ở đáy. |
| **US-G02** | Là một **khách vãng lai**, tôi muốn lọc sản phẩm theo Danh mục, Hãng, tìm kiếm theo từ khóa và sắp xếp theo giá để tìm đúng thiết bị cần mua. | - Lọc mượt theo: Tất cả / Điện thoại / Laptop / Phụ kiện.<br>- Lọc theo Hãng (Apple, Samsung, Xiaomi, OPPO, ASUS, Dell, Anker, Logitech...).<br>- Sắp xếp Giá tăng dần / giảm dần và tìm kiếm không phân biệt hoa thường. |
| **US-G03** | Là một **khách vãng lai**, tôi muốn đổi Dung lượng và Màu sắc trên thẻ sản phẩm hoặc trang chi tiết để xem đúng giá bán, mã SKU và tồn kho của phiên bản đó. | - Mỗi tổ hợp Dung lượng × Màu sắc cập nhật tức thời: Mã SKU, Giá bán gồm VAT, dòng bóc tách trước thuế/VAT, số lượng tồn kho và sắc nền.<br>- Bảng thông số kỹ thuật hiển thị đầy đủ dạng hairline. |
| **US-G04** | Là một **khách vãng lai**, tôi muốn thêm nhiều biến thể khác nhau vào giỏ hàng tạm trước khi đăng nhập. | - Giỏ hàng lưu trong `Session["Cart"]` theo `VariantId` (không gộp sai 2 màu/dung lượng của cùng 1 máy).<br>- Chặn tăng số lượng vượt quá `StockQty`. |
| **US-G05** | Là một **hệ thống**, tôi muốn chặn khách vãng lai ở bước thanh toán để đảm bảo mọi đơn hàng đều gắn với một tài khoản cụ thể. | - Khi Guest nhấn **Xác nhận đặt hàng / Thanh toán**, Server chặn bằng `[Authorize]` và chuyển hướng sang `/Account/Login?returnUrl=/Checkout`.<br>- Sau khi đăng nhập thành công, giỏ hàng tạm được giữ nguyên và đưa thẳng vào trang Checkout. |

---

### 2.2. Phân hệ Khách hàng (User đã đăng nhập)

| Mã US | User Story | Tiêu chí chấp nhận (Acceptance Criteria) |
| :--- | :--- | :--- |
| **US-U01** | Là một **khách hàng**, tôi muốn đăng ký, đăng nhập và đăng xuất tài khoản một cách an toàn. | - Validation 2 lớp: Email đúng định dạng & không trùng, SĐT 10 số VN, mật khẩu ≥ 6 ký tự và xác nhận khớp.<br>- Tài khoản bị khóa (`IsActive = false`) hoặc đã xóa mềm (`IsDeleted = true`) không thể đăng nhập.<br>- Admin đăng nhập tự chuyển về `/Admin/Dashboard`; User quay về `returnUrl` hoặc Trang chủ. |
| **US-U02** | Là một **khách hàng**, tôi muốn thanh toán đơn hàng trên 1 trang gọn nhẹ bằng COD hoặc VietQR và có thể yêu cầu xuất hóa đơn VAT công ty. | - Nhập Họ tên, SĐT, Địa chỉ nhận hàng.<br>- Chọn **COD** hoặc **VietQR** (hiển thị mã QR kèm nội dung mã đơn).<br>- Khi tích *Yêu cầu xuất hóa đơn GTGT công ty*, mở form bắt buộc: Tên doanh nghiệp, Mã số thuế (10 hoặc 13 chữ số), Email nhận HĐĐT.<br>- Hiển thị rõ tổng trước thuế, tiền VAT và tổng thanh toán. |
| **US-U03** | Là một **khách hàng**, tôi muốn xem lịch sử đơn hàng cá nhân và tự hủy đơn khi shop chưa xác nhận để chủ động quản lý việc mua sắm. | - Hiển thị trạng thái: `Chờ xác nhận` → `Đang giao` → `Hoàn tất` / `Đã hủy`.<br>- Chỉ được phép nhấn **Hủy đơn** khi trạng thái còn là `Chờ xác nhận`; hệ thống tự hoàn lại `StockQty` cho từng `VariantId`. |
| **US-U04** *(Mở rộng)* | Là một **khách hàng**, tôi muốn đánh giá sản phẩm đã mua thành công và tra cứu thời hạn bảo hành bằng Mã đơn hoặc SĐT. | - Chỉ User có đơn `Hoàn tất` mới gửi được đánh giá 1–5 sao.<br>- Tra cứu bảo hành hiển thị ngày mua và số tháng bảo hành còn lại. |

---

### 2.3. Phân hệ Quản trị viên (Admin Toàn quyền)

| Mã US | User Story | Tiêu chí chấp nhận (Acceptance Criteria) |
| :--- | :--- | :--- |
| **US-A01** | Là một **Admin**, tôi muốn xem trang **Dashboard** tổng hợp doanh thu, thuế GTGT, giá vốn và lợi nhuận gộp theo Tháng/Quý/Năm để phục vụ kế toán và đối chiếu thuế. | - Menu sidebar đổi gọn thành **Dashboard**.<br>- 4 KPI chính: Tổng thu (gồm VAT), Doanh thu thuần (chưa VAT), Thuế GTGT đầu ra tách nhóm 10%/8%, Lợi nhuận gộp (sau COGS).<br>- Biểu đồ cột đôi (Doanh thu thuần & Lợi nhuận gộp), tiến độ xuất HĐĐT, tồn kho, COD chờ thu, bảng kê bán ra và nút **Xuất Excel**. |
| **US-A02** | Là một **Admin**, tôi muốn tìm kiếm đơn hàng theo Tên khách, Mã đơn hoặc Tên sản phẩm và sắp xếp theo thời gian để xử lý đơn nhanh chóng. | - Có dropdown chọn phạm vi tìm: *Tất cả / Tên khách hàng / Mã đơn hàng / Tên sản phẩm*.<br>- Có bộ sắp xếp thời gian: **Mới nhất trước / Cũ nhất trước** kết hợp lọc Trạng thái đơn.<br>- Duyệt đơn tự trừ kho; Hủy đơn tự hoàn kho; hỗ trợ nhập số HĐĐT. |
| **US-A03** | Là một **Admin**, tôi muốn nhập sản phẩm mới (tải ảnh, mô tả, thông số điện thoại, biến thể) ở **khung phía trên** và xem bảng danh sách **rộng 100%** bên dưới để không bị bó hẹp dữ liệu. | - Khung nhập liệu đặt phía trên (Full-width) có nút **Thu gọn / Mở rộng**.<br>- Hỗ trợ tải ảnh từ máy tính (có preview) hoặc dán URL ảnh; nhập *Editorial Story*, đầy đủ thông số điện thoại (Màn hình, Chip, RAM, ROM, Camera, Pin & Sạc, OS, SIM/Kết nối/IP68), mã màu HEX, giá vốn, giá bán gồm VAT và SL nhập kho.<br>- Nếu trùng Tên + Hãng → thêm biến thể mới; nếu chưa → tạo sản phẩm mới và đồng bộ ngay sang Storefront.<br>- Bảng danh sách 13 cột rộng 100% có lọc danh mục, tìm SKU/tên và nút xóa biến thể. |
| **US-A04** | Là một **Admin**, tôi muốn theo dõi tỉ lệ nhận hàng và tỉ lệ hủy hàng của từng User, cũng như khóa hoặc xóa tài khoản vi phạm. | - Hiển thị cột **Tỉ lệ nhận hàng** (thanh xanh lá `#7B9669`) và **Tỉ lệ hủy hàng** (cảnh báo đỏ `#A84444` khi ≥ 40%).<br>- Có tìm kiếm theo tên/email/SĐT, nút Khóa/Mở khóa và nút **Xóa tài khoản** (hộp thoại xác nhận).<br>- Chặn khóa/xóa tài khoản Super Admin.<br>- Xóa tài khoản đã có đơn hàng phải áp dụng **Xóa mềm (`IsDeleted = true`)** để giữ nguyên chứng từ kế toán. |
| **US-A05** | Là một **Admin**, tôi muốn ghi nhận phiếu nhập kho và xem **Audit Log** để truy vết mọi thay đổi nhạy cảm trong hệ thống. | - Ghi `InventoryTransactions` mỗi khi nhập kho / duyệt đơn / hủy đơn.<br>- Tự động ghi `AuditLogs` khi thêm/xóa sản phẩm/SKU, duyệt/hủy đơn, cấp HĐĐT, khóa/mở/xóa User. |

---

## 3. Công thức Kế toán, Thuế GTGT & Uy tín Khách hàng

### 3.1. Bóc tách VAT ngược (Giá niêm yết đã bao gồm VAT)

Chỉ tính trên các đơn hàng hợp lệ có trạng thái `Hoàn tất` dựa vào dữ liệu **Snapshot** tại `OrderDetails`:

$$\text{LineTotalInclVat} = \text{Quantity} \times \text{UnitPriceInclVatAtSale}$$

$$\text{LineRevenueBeforeVat} = \text{Round}\!\left(\frac{\text{LineTotalInclVat}}{1 + \frac{\text{VatRateAtSale}}{100}},\, 0\right)$$

$$\text{LineVatAmount} = \text{LineTotalInclVat} - \text{LineRevenueBeforeVat}$$

$$\text{LineCogs} = \text{Quantity} \times \text{CostPriceAtSale}$$

$$\text{GrossProfit} = \sum \text{LineRevenueBeforeVat} - \sum \text{LineCogs}$$

**Ví dụ kiểm chứng:**
- `01 × iPhone 16 Pro Max 256GB` (VAT 10%, Giá vốn `27.400.000 ₫`, Giá bán gồm VAT `32.990.000 ₫`):
  - Doanh thu chưa VAT = `29.990.909 ₫`
  - Tiền thuế GTGT = `2.999.091 ₫`
  - Lợi nhuận gộp = `2.590.909 ₫`
- `01 × Sạc Anker Nano II GaN 65W` (VAT 8%, Giá vốn `660.000 ₫`, Giá bán gồm VAT `990.000 ₫`):
  - Doanh thu chưa VAT = `916.667 ₫`
  - Tiền thuế GTGT = `73.333 ₫`
  - Lợi nhuận gộp = `256.667 ₫`

### 3.2. Tỉ lệ nhận hàng & Tỉ lệ hủy hàng (Quản lý User)

$$\text{TotalResolvedOrders} = \text{DeliveredCount} + \text{CancelledCount}$$

$$\text{DeliveryRate (\%)} = \text{Round}\!\left(\frac{\text{DeliveredCount}}{\text{TotalResolvedOrders}} \times 100,\, 0\right)$$

$$\text{CancellationRate (\%)} = \text{Round}\!\left(\frac{\text{CancelledCount}}{\text{TotalResolvedOrders}} \times 100,\, 0\right)$$

---

## 4. Ánh xạ Kỹ thuật ASP.NET MVC, EF Code First & LINQ

### 4.1. Danh sách 9 lớp Entity cốt lõi (`SageTechDbContext`)
1. `Products` (`ProductId`, `ProductName`, `Slug`, `CategoryId`, `BrandId`, `ShortStory`, `SpecsJson`, `VatRate`, `WarrantyText`, `TintHex`, `DefaultImageUrl`, `IsActive`)
2. `ProductVariants` (`VariantId`, `ProductId`, `SKU` [Unique], `Capacity`, `ColorName`, `ColorHex`, `TintHex`, `CostPrice`, `SalePriceInclVat`, `StockQty`, `ImageUrl`, `IsActive`)
3. `Orders` (`OrderId`, `OrderCode` [Unique], `CreatedAt`, `UserId`, `CustomerName`, `Phone`, `Address`, `TotalBeforeVat`, `TotalVat`, `DiscountAmount`, `GrandTotal`, `PaymentMethod`, `OrderStatus`, `PaymentStatus`, `RequireVatInvoice`, `TaxCode`, `CompanyName`, `InvoiceEmail`, `InvoiceNo`)
4. `OrderDetails` (`OrderDetailId`, `OrderId`, `VariantId`, `SkuSnapshot`, `ProductNameSnapshot`, `Quantity`, `UnitPriceInclVatAtSale`, `CostPriceAtSale`, `VatRateAtSale`)
5. `Users` (`UserId`, `FullName`, `Email` [Unique], `PasswordHash`, `Phone`, `Role`, `IsActive`, `IsDeleted`, `CreatedAt`, `DeletedAt`)
6. `InventoryTransactions` (`TransId`, `VariantId`, `CreatedByAdminId`, `Type`, `Quantity`, `UnitCost`, `ReferenceCode`, `CreatedAt`)
7. `AuditLogs` (`LogId`, `AdminUserId`, `Module`, `Action`, `Detail`, `CreatedAt`)
8. `Categories` (`CategoryId`, `Name`, `Slug`, `IsActive`)
9. `Brands` (`BrandId`, `BrandName`, `IsActive`)

*(Mở rộng giai đoạn 2: `Vouchers`, `Reviews`)*

### 4.2. Ánh xạ Controller & Toán tử LINQ to Entities
| Route | Controller | LINQ áp dụng |
| :--- | :--- | :--- |
| `/`, `/Home/Index` | `HomeController` | `.Where()`, `.OrderByDescending()`, `.Take()`, `.ToList()` |
| `/Products`, `/Products/Detail/{slug}` | `ProductsController` | `.Where()`, `.OrderBy()`, `.Skip()`, `.Take()`, `.FirstOrDefault()` |
| `/Cart/*` | `CartController` | `.Find()`, `.SingleOrDefault()` |
| `/Checkout/*` `[Authorize]` | `CheckoutController` | `.Find()`, `.Add()`, `.Sum()`, `SaveChanges()` trong Transaction |
| `/Account/*` | `AccountController` | `.FirstOrDefault()`, `.Where()`, `.OrderByDescending()` |
| `/Admin/Dashboard` | `Areas/Admin/DashboardController` | `.Where()`, `.GroupBy()`, `.Count()`, `.Sum()` |
| `/Admin/Orders` | `Areas/Admin/OrdersController` | `.Where()`, `.OrderBy()` / `.OrderByDescending()`, `.Find()` |
| `/Admin/Products` | `Areas/Admin/ProductsController` | `.Where()`, `.SingleOrDefault()`, `.Add()`, `.Remove()` |
| `/Admin/Users` | `Areas/Admin/UsersController` | `.Where()`, `.Count()`, `.Sum()`, `.Find()` |
| `/Admin/AuditLogs` | `Areas/Admin/AuditLogsController` | `.OrderByDescending()`, `.Take()`, `.ToList()` |
