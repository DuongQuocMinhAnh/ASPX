using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX.Models
{
    public class SageTechDbInitializer : CreateDatabaseIfNotExists<SageTechDbContext>
    {
        protected override void Seed(SageTechDbContext context)
        {
            // 1. Tài khoản mẫu: 1 Admin + 3 User (gồm 1 user nhận hàng tốt + 1 user hủy 80% theo UAT-06)
            var admin = new Users
            {
                FullName = "Quản trị viên SageTech",
                Email = "admin@sagetech.vn",
                PasswordHash = SecurityHelper.HashPassword("Admin@123"),
                Phone = "0901000001",
                Role = "Admin",
                IsActive = true,
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 1, 5, 8, 30, 0)
            };

            var customer = new Users
            {
                FullName = "Nguyễn Minh Anh",
                Email = "khachhang@sagetech.vn",
                PasswordHash = SecurityHelper.HashPassword("User@123"),
                Phone = "0909123456",
                Role = "User",
                IsActive = true,
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 1, 12, 10, 15, 0)
            };

            var customerVip = new Users
            {
                FullName = "Trần Minh Quân",
                Email = "quan.tran@sagetech.vn",
                PasswordHash = SecurityHelper.HashPassword("User@123"),
                Phone = "0912345678",
                Role = "User",
                IsActive = true,
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 1, 20, 14, 0, 0)
            };

            var customerHighCancel = new Users
            {
                FullName = "Phạm Văn Hủy",
                Email = "huy.pham@sagetech.vn",
                PasswordHash = SecurityHelper.HashPassword("User@123"),
                Phone = "0987654321",
                Role = "User",
                IsActive = true,
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 2, 10, 9, 45, 0)
            };

            context.Users.AddRange(new[] { admin, customer, customerVip, customerHighCancel });
            context.SaveChanges();

            // 2. Danh mục sản phẩm
            var catPhone = new Categories { Name = "Điện thoại", Slug = "PHONE", IsActive = true };
            var catLaptop = new Categories { Name = "Laptop", Slug = "LAPTOP", IsActive = true };
            var catAccessory = new Categories { Name = "Phụ kiện", Slug = "ACCESSORY", IsActive = true };

            context.Categories.AddRange(new[] { catPhone, catLaptop, catAccessory });
            context.SaveChanges();

            // 3. Thương hiệu
            var apple = new Brands { BrandName = "Apple", IsActive = true };
            var samsung = new Brands { BrandName = "Samsung", IsActive = true };
            var dell = new Brands { BrandName = "Dell", IsActive = true };
            var anker = new Brands { BrandName = "Anker", IsActive = true };
            var logitech = new Brands { BrandName = "Logitech", IsActive = true };

            context.Brands.AddRange(new[] { apple, samsung, dell, anker, logitech });
            context.SaveChanges();

            // 4. Sản phẩm mẫu (ĐT/Laptop VAT 10%, Phụ kiện VAT 8%)
            var iphone = new Products
            {
                ProductName = "iPhone 16 Pro Max",
                Slug = "iphone-16-pro-max",
                CategoryId = catPhone.CategoryId,
                BrandId = apple.BrandId,
                ShortStory = "Khung Titan cấp 5 siêu bền, chip A18 Pro mạnh mẽ cùng nút điều khiển Camera chuyên nghiệp.",
                SpecsJson = "{\"Màn hình\":\"6.9\\\" Super Retina XDR 120Hz\",\"Chip\":\"Apple A18 Pro\",\"RAM\":\"8GB\",\"Camera\":\"48MP Fusion + Tele 5x\",\"Pin & Sạc\":\"4.685 mAh, MagSafe 25W\",\"Hệ điều hành\":\"iOS 18\",\"Kết nối\":\"5G, eSIM, IP68\"}",
                VatRate = 10.00m,
                WarrantyText = "12 tháng chính hãng Apple VN",
                TintHex = "#5E4634",
                DefaultImageUrl = "/Content/images/products/iphone-16-pro-max.png",
                IsActive = true,
                ProductVariants = new List<ProductVariants>
                {
                    new ProductVariants
                    {
                        SKU = "IP16PM-256-DESERT",
                        Capacity = "256GB",
                        ColorName = "Titan Sa Mạc",
                        ColorHex = "#C2A388",
                        TintHex = "#5E4634",
                        CostPrice = 27400000m,
                        SalePriceInclVat = 32990000m,
                        StockQty = 15,
                        ImageUrl = "/Content/images/products/iphone-16-pro-max-desert.png",
                        IsActive = true
                    },
                    new ProductVariants
                    {
                        SKU = "IP16PM-512-BLACK",
                        Capacity = "512GB",
                        ColorName = "Titan Đen",
                        ColorHex = "#2B2B2B",
                        TintHex = "#342223",
                        CostPrice = 32000000m,
                        SalePriceInclVat = 38990000m,
                        StockQty = 8,
                        ImageUrl = "/Content/images/products/iphone-16-pro-max-black.png",
                        IsActive = true
                    }
                }
            };

            var galaxy = new Products
            {
                ProductName = "Samsung Galaxy S25 Ultra",
                Slug = "samsung-galaxy-s25-ultra",
                CategoryId = catPhone.CategoryId,
                BrandId = samsung.BrandId,
                ShortStory = "Galaxy AI thế hệ mới tích hợp bút S Pen và hệ thống camera 200MP sắc nét.",
                SpecsJson = "{\"Màn hình\":\"6.9\\\" Dynamic AMOLED 2X 120Hz\",\"Chip\":\"Snapdragon 8 Elite\",\"RAM\":\"12GB\",\"Camera\":\"200MP + 50MP + 10MP\",\"Pin & Sạc\":\"5.000 mAh, 45W\",\"Hệ điều hành\":\"Android 15\",\"Kết nối\":\"5G, 2 SIM, S-Pen, IP68\"}",
                VatRate = 10.00m,
                WarrantyText = "12 tháng chính hãng Samsung VN",
                TintHex = "#164B34",
                DefaultImageUrl = "/Content/images/products/galaxy-s25-ultra.png",
                IsActive = true,
                ProductVariants = new List<ProductVariants>
                {
                    new ProductVariants
                    {
                        SKU = "S25U-256-SILVER",
                        Capacity = "256GB",
                        ColorName = "Xám Titan",
                        ColorHex = "#8C8D8F",
                        TintHex = "#164B34",
                        CostPrice = 25000000m,
                        SalePriceInclVat = 29990000m,
                        StockQty = 12,
                        ImageUrl = "/Content/images/products/galaxy-s25-ultra-silver.png",
                        IsActive = true
                    }
                }
            };

            var xps = new Products
            {
                ProductName = "Dell XPS 13 9345",
                Slug = "dell-xps-13-9345",
                CategoryId = catLaptop.CategoryId,
                BrandId = dell.BrandId,
                ShortStory = "Thiết kế nhôm nguyên khối tinh giản, mỏng nhẹ vượt trội cho công việc di động.",
                SpecsJson = "{\"Màn hình\":\"13.4\\\" FHD+ 120Hz\",\"Chip\":\"Snapdragon X Elite\",\"RAM\":\"16GB LPDDR5x\",\"Camera\":\"FHD IR Webcam\",\"Pin & Sạc\":\"55Wh, USB-C 60W\",\"Hệ điều hành\":\"Windows 11\",\"Kết nối\":\"Wi-Fi 7, 2× USB4\"}",
                VatRate = 10.00m,
                WarrantyText = "12 tháng ProSupport Dell VN",
                TintHex = "#404E3B",
                DefaultImageUrl = "/Content/images/products/dell-xps-13.png",
                IsActive = true,
                ProductVariants = new List<ProductVariants>
                {
                    new ProductVariants
                    {
                        SKU = "XPS13-512-PLATINUM",
                        Capacity = "512GB",
                        ColorName = "Bạc Platinum",
                        ColorHex = "#D4D5D7",
                        TintHex = "#404E3B",
                        CostPrice = 28500000m,
                        SalePriceInclVat = 34990000m,
                        StockQty = 6,
                        ImageUrl = "/Content/images/products/dell-xps-13-platinum.png",
                        IsActive = true
                    }
                }
            };

            var macbook = new Products
            {
                ProductName = "MacBook Air 13\" M3",
                Slug = "macbook-air-13-m3",
                CategoryId = catLaptop.CategoryId,
                BrandId = apple.BrandId,
                ShortStory = "Mỏng 11.3 mm với vỏ nhôm nguyên khối yên tĩnh tuyệt đối, thời lượng pin đến 18 giờ.",
                SpecsJson = "{\"Màn hình\":\"13.6\\\" Liquid Retina\",\"Chip\":\"Apple M3 8-Core\",\"RAM\":\"16GB Unified\",\"Camera\":\"1080p FaceTime HD\",\"Pin & Sạc\":\"18 giờ, MagSafe 3\",\"Hệ điều hành\":\"macOS Sequoia\",\"Kết nối\":\"2× Thunderbolt, Wi-Fi 6E\"}",
                VatRate = 10.00m,
                WarrantyText = "12 tháng chính hãng Apple VN",
                TintHex = "#4F5D4B",
                DefaultImageUrl = "/Content/images/products/macbook-air-m3.png",
                IsActive = true,
                ProductVariants = new List<ProductVariants>
                {
                    new ProductVariants
                    {
                        SKU = "MBA-M3-16-512-SIL",
                        Capacity = "16GB / 512GB",
                        ColorName = "Bạc (Silver)",
                        ColorHex = "#C8CCC8",
                        TintHex = "#4F5D4B",
                        CostPrice = 26800000m,
                        SalePriceInclVat = 31990000m,
                        StockQty = 10,
                        ImageUrl = "/Content/images/products/macbook-air-m3-silver.png",
                        IsActive = true
                    }
                }
            };

            var ankerCharger = new Products
            {
                ProductName = "Sạc Anker Nano II GaN 65W",
                Slug = "sac-anker-nano-ii-gan-65w",
                CategoryId = catAccessory.CategoryId,
                BrandId = anker.BrandId,
                ShortStory = "Củ sạc nhanh công nghệ GaN II siêu nhỏ gọn, tương thích điện thoại, tablet và laptop.",
                SpecsJson = "{\"Màn hình\":\"—\",\"Chip\":\"GaN II PowerIQ 3.0\",\"RAM\":\"—\",\"Camera\":\"—\",\"Pin & Sạc\":\"65W Max (2× C, 1× A)\",\"Hệ điều hành\":\"Tương thích đa thiết bị\",\"Kết nối\":\"USB-C PD 3.0 / PPS\"}",
                VatRate = 8.00m,
                WarrantyText = "18 tháng 1 đổi 1 chính hãng",
                TintHex = "#6D101B",
                DefaultImageUrl = "/Content/images/products/anker-nano-65w.png",
                IsActive = true,
                ProductVariants = new List<ProductVariants>
                {
                    new ProductVariants
                    {
                        SKU = "ANK-NANO2-65W-BLK",
                        Capacity = "65W",
                        ColorName = "Đen Nhám",
                        ColorHex = "#1E1E1E",
                        TintHex = "#6D101B",
                        CostPrice = 660000m,
                        SalePriceInclVat = 990000m,
                        StockQty = 40,
                        ImageUrl = "/Content/images/products/anker-nano-65w-black.png",
                        IsActive = true
                    }
                }
            };

            var mxMaster = new Products
            {
                ProductName = "Chuột Logitech MX Master 3S",
                Slug = "chuot-logitech-mx-master-3s",
                CategoryId = catAccessory.CategoryId,
                BrandId = logitech.BrandId,
                ShortStory = "Con lăn điện từ MagSpeed siêu êm, cảm biến 8000 DPI làm việc mượt trên mặt kính.",
                SpecsJson = "{\"Màn hình\":\"—\",\"Chip\":\"Darkfield 8000 DPI\",\"RAM\":\"—\",\"Camera\":\"—\",\"Pin & Sạc\":\"USB-C, 70 ngày dùng\",\"Hệ điều hành\":\"Windows / macOS / Linux\",\"Kết nối\":\"Bluetooth & Logi Bolt\"}",
                VatRate = 8.00m,
                WarrantyText = "12 tháng chính hãng Logitech",
                TintHex = "#5E564F",
                DefaultImageUrl = "/Content/images/products/mx-master-3s.png",
                IsActive = true,
                ProductVariants = new List<ProductVariants>
                {
                    new ProductVariants
                    {
                        SKU = "LOG-MX3S-GRAPHITE",
                        Capacity = "8000 DPI",
                        ColorName = "Xám Graphite",
                        ColorHex = "#4C4E52",
                        TintHex = "#5E564F",
                        CostPrice = 1750000m,
                        SalePriceInclVat = 2490000m,
                        StockQty = 25,
                        ImageUrl = "/Content/images/products/mx-master-3s-graphite.png",
                        IsActive = true
                    }
                }
            };

            context.Products.AddRange(new[] { iphone, galaxy, xps, macbook, ankerCharger, mxMaster });
            context.SaveChanges();

            // 5. Seed dữ liệu đơn hàng trải đều các Tháng/Quý trong năm 2026 + Sổ kho + Audit Log
            EnsureDemoOrdersSeeded(context);

            base.Seed(context);
        }

        /// <summary>
        /// Bổ sung dữ liệu mẫu đơn hàng (Hoàn tất / Đã hủy / Chờ xác nhận / Đang giao),
        /// sổ kho và AuditLog một cách an toàn (không chèn trùng nếu Orders đã có dữ liệu).
        /// </summary>
        public static void EnsureDemoOrdersSeeded(SageTechDbContext context)
        {
            if (context.Orders.Any())
            {
                return;
            }

            var admin = context.Users.FirstOrDefault(u => u.Role == "Admin");
            if (admin == null)
            {
                return;
            }

            var userMain = context.Users.FirstOrDefault(u => u.Email == "khachhang@sagetech.vn") ?? admin;
            var userVip = context.Users.FirstOrDefault(u => u.Email == "quan.tran@sagetech.vn") ?? userMain;
            var userHighCancel = context.Users.FirstOrDefault(u => u.Email == "huy.pham@sagetech.vn") ?? userMain;

            var variants = context.ProductVariants
                .Include(v => v.Products)
                .ToDictionary(v => v.SKU, StringComparer.OrdinalIgnoreCase);

            Func<string, ProductVariants> getVar = sku =>
            {
                ProductVariants v;
                return variants.TryGetValue(sku, out v) ? v : null;
            };

            // Ghi sổ kho IMPORT ban đầu cho các biến thể còn tồn kho (>= 1 để khớp [Range(1, ...)])
            foreach (var v in variants.Values.Where(x => x.StockQty >= 1))
            {
                context.InventoryTransactions.Add(new InventoryTransactions
                {
                    VariantId = v.VariantId,
                    CreatedByAdminId = admin.UserId,
                    Type = "IMPORT",
                    Quantity = v.StockQty,
                    UnitCost = v.CostPrice,
                    ReferenceCode = "INIT-2026",
                    CreatedAt = new DateTime(2026, 1, 10, 9, 0, 0)
                });
            }

            var seedSpecs = new List<SeedOrderSpec>
            {
                // Q1 / 2026
                new SeedOrderSpec("ST20260214-Q1A", new DateTime(2026, 2, 14, 10, 20, 0), userMain, "COD", "Hoàn tất", "Đã thanh toán", true, "0312345678", "Công ty TNHH Bình Minh", "ketoan@binhminh.vn", "HD-2026-0001", new[] { new SeedOrderItem("IP16PM-256-DESERT", 1) }),
                new SeedOrderSpec("ST20260228-Q1B", new DateTime(2026, 2, 28, 15, 45, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0002", new[] { new SeedOrderItem("ANK-NANO2-65W-BLK", 4), new SeedOrderItem("LOG-MX3S-GRAPHITE", 2) }),
                new SeedOrderSpec("ST20260319-Q1C", new DateTime(2026, 3, 19, 11, 10, 0), userMain, "VietQR", "Hoàn tất", "Đã thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("MBA-M3-16-512-SIL", 1) }),

                // Q2 / 2026
                new SeedOrderSpec("ST20260508-Q2A", new DateTime(2026, 5, 8, 9, 30, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0003", new[] { new SeedOrderItem("XPS13-512-PLATINUM", 1), new SeedOrderItem("LOG-MX3S-GRAPHITE", 1) }),
                new SeedOrderSpec("ST20260612-Q2B", new DateTime(2026, 6, 12, 16, 15, 0), userMain, "COD", "Hoàn tất", "Đã thanh toán", true, "0312345678", "Công ty TNHH Bình Minh", "ketoan@binhminh.vn", "HD-2026-0004", new[] { new SeedOrderItem("S25U-256-SILVER", 1), new SeedOrderItem("ANK-NANO2-65W-BLK", 2) }),
                new SeedOrderSpec("ST20260624-Q2C", new DateTime(2026, 6, 24, 14, 0, 0), userVip, "COD", "Đã hủy", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("IP16PM-512-BLACK", 1) }),

                // Q3 / 2026
                new SeedOrderSpec("ST20260805-Q3A", new DateTime(2026, 8, 5, 13, 25, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0005", new[] { new SeedOrderItem("IP16PM-512-BLACK", 1) }),
                new SeedOrderSpec("ST20260821-Q3B", new DateTime(2026, 8, 21, 17, 5, 0), userMain, "COD", "Hoàn tất", "Đã thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("LOG-MX3S-GRAPHITE", 3), new SeedOrderItem("ANK-NANO2-65W-BLK", 3) }),
                new SeedOrderSpec("ST20260917-Q3C", new DateTime(2026, 9, 17, 10, 50, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0315556667", "Agency Thiết Kế Lá", "finance@lastudio.vn", "HD-2026-0006", new[] { new SeedOrderItem("MBA-M3-16-512-SIL", 1), new SeedOrderItem("LOG-MX3S-GRAPHITE", 1) }),

                // Q4 / 2026 — Tháng 10
                new SeedOrderSpec("ST20261006-T10A", new DateTime(2026, 10, 6, 9, 15, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0007", new[] { new SeedOrderItem("XPS13-512-PLATINUM", 1) }),
                new SeedOrderSpec("ST20261018-T10B", new DateTime(2026, 10, 18, 15, 40, 0), userMain, "COD", "Hoàn tất", "Đã thanh toán", true, "0312345678", "Công ty TNHH Bình Minh", "ketoan@binhminh.vn", "HD-2026-0008", new[] { new SeedOrderItem("ANK-NANO2-65W-BLK", 5) }),
                // UAT-06: Hủy #1 của Phạm Văn Hủy
                new SeedOrderSpec("ST20261025-H1", new DateTime(2026, 10, 25, 20, 10, 0), userHighCancel, "COD", "Đã hủy", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("S25U-256-SILVER", 1) }),

                // Q4 / 2026 — Tháng 11
                new SeedOrderSpec("ST20261104-T11A", new DateTime(2026, 11, 4, 10, 5, 0), userMain, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0312345678", "Công ty TNHH Bình Minh", "ketoan@binhminh.vn", "HD-2026-0009", new[] { new SeedOrderItem("IP16PM-256-DESERT", 1), new SeedOrderItem("ANK-NANO2-65W-BLK", 1) }),
                new SeedOrderSpec("ST20261116-T11B", new DateTime(2026, 11, 16, 14, 30, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0010", new[] { new SeedOrderItem("MBA-M3-16-512-SIL", 1), new SeedOrderItem("LOG-MX3S-GRAPHITE", 2) }),
                // UAT-06: Hủy #2 & #3 của Phạm Văn Hủy
                new SeedOrderSpec("ST20261120-H2", new DateTime(2026, 11, 20, 19, 15, 0), userHighCancel, "COD", "Đã hủy", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("IP16PM-256-DESERT", 1) }),
                new SeedOrderSpec("ST20261128-H3", new DateTime(2026, 11, 28, 21, 0, 0), userHighCancel, "COD", "Đã hủy", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("XPS13-512-PLATINUM", 1) }),

                // Q4 / 2026 — Tháng 12 (Tuần 1–4)
                // UAT-03 exact check: 01 × iPhone 16 Pro Max 256GB (32.990.000, VAT 10%, COGS 27.400.000) -> DT 29.990.909, VAT 2.999.091, Lãi gộp 2.590.909
                new SeedOrderSpec("ST20261203-UAT03", new DateTime(2026, 12, 3, 9, 30, 0), userMain, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0312345678", "Công ty TNHH Bình Minh", "ketoan@binhminh.vn", "HD-2026-0011", new[] { new SeedOrderItem("IP16PM-256-DESERT", 1) }),
                // Tuần 2: Phụ kiện VAT 8%
                new SeedOrderSpec("ST20261209-T12W2", new DateTime(2026, 12, 9, 14, 15, 0), userVip, "COD", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0012", new[] { new SeedOrderItem("ANK-NANO2-65W-BLK", 3), new SeedOrderItem("LOG-MX3S-GRAPHITE", 2) }),
                // UAT-06: 1 đơn Hoàn tất + Hủy #4 của Phạm Văn Hủy -> 1 nhận / 4 hủy = 20% / 80%
                new SeedOrderSpec("ST20261211-HOK", new DateTime(2026, 12, 11, 10, 0, 0), userHighCancel, "COD", "Hoàn tất", "Đã thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("ANK-NANO2-65W-BLK", 1) }),
                new SeedOrderSpec("ST20261213-H4", new DateTime(2026, 12, 13, 18, 25, 0), userHighCancel, "COD", "Đã hủy", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("LOG-MX3S-GRAPHITE", 1) }),
                // Tuần 3: Đơn hỗn hợp 10% + 8% và 1 đơn chờ xuất HĐĐT
                new SeedOrderSpec("ST20261216-T12W3A", new DateTime(2026, 12, 16, 11, 40, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0318889999", "Studio Kiến Trúc Mộc", "acc@mocstudio.vn", "HD-2026-0013", new[] { new SeedOrderItem("S25U-256-SILVER", 1), new SeedOrderItem("ANK-NANO2-65W-BLK", 2) }),
                new SeedOrderSpec("ST20261218-T12W3B", new DateTime(2026, 12, 18, 16, 20, 0), userMain, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0312345678", "Công ty TNHH Bình Minh", "ketoan@binhminh.vn", null, new[] { new SeedOrderItem("XPS13-512-PLATINUM", 1) }),
                // Tuần 4: Hoàn tất + đơn COD đang xử lý để test COD chờ thu
                new SeedOrderSpec("ST20261224-T12W4A", new DateTime(2026, 12, 24, 15, 10, 0), userVip, "VietQR", "Hoàn tất", "Đã thanh toán", true, "0315556667", "Agency Thiết Kế Lá", "finance@lastudio.vn", "HD-2026-0014", new[] { new SeedOrderItem("MBA-M3-16-512-SIL", 1) }),
                new SeedOrderSpec("ST20261227-T12P1", new DateTime(2026, 12, 27, 13, 0, 0), userMain, "COD", "Chờ xác nhận", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("S25U-256-SILVER", 1) }),
                new SeedOrderSpec("ST20261228-T12P2", new DateTime(2026, 12, 28, 10, 45, 0), userVip, "COD", "Đang giao", "Chưa thanh toán", false, null, null, null, null, new[] { new SeedOrderItem("LOG-MX3S-GRAPHITE", 1), new SeedOrderItem("ANK-NANO2-65W-BLK", 1) })
            };

            foreach (var spec in seedSpecs)
            {
                decimal totalBeforeVat = 0m;
                decimal totalVat = 0m;
                var details = new List<OrderDetails>();

                foreach (var item in spec.Items)
                {
                    var v = getVar(item.Sku);
                    if (v == null)
                    {
                        continue;
                    }

                    decimal lineInclVat = v.SalePriceInclVat * item.Qty;
                    decimal lineCost = v.CostPrice * item.Qty;
                    var breakdown = VatHelper.TachVatNguoc(lineInclVat, lineCost, v.Products.VatRate / 100m);

                    totalBeforeVat += breakdown.DoanhThuTruocThue;
                    totalVat += breakdown.TienVat;

                    details.Add(new OrderDetails
                    {
                        VariantId = v.VariantId,
                        SkuSnapshot = v.SKU,
                        ProductNameSnapshot = v.Products.ProductName + " (" + v.Capacity + " - " + v.ColorName + ")",
                        Quantity = item.Qty,
                        UnitPriceInclVatAtSale = v.SalePriceInclVat,
                        CostPriceAtSale = v.CostPrice,
                        VatRateAtSale = v.Products.VatRate
                    });
                }

                if (details.Count == 0)
                {
                    continue;
                }

                var order = new Orders
                {
                    OrderCode = spec.OrderCode,
                    CreatedAt = spec.CreatedAt,
                    UserId = spec.User.UserId,
                    CustomerName = spec.User.FullName,
                    Phone = spec.User.Phone,
                    Address = "123 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh",
                    TotalBeforeVat = totalBeforeVat,
                    TotalVat = totalVat,
                    DiscountAmount = 0m,
                    GrandTotal = totalBeforeVat + totalVat,
                    PaymentMethod = spec.PaymentMethod,
                    OrderStatus = spec.OrderStatus,
                    PaymentStatus = spec.PaymentStatus,
                    RequireVatInvoice = spec.RequireVatInvoice,
                    TaxCode = spec.TaxCode,
                    CompanyName = spec.CompanyName,
                    InvoiceEmail = spec.InvoiceEmail,
                    InvoiceNo = spec.InvoiceNo
                };

                foreach (var d in details)
                {
                    order.OrderDetails.Add(d);

                    context.InventoryTransactions.Add(new InventoryTransactions
                    {
                        VariantId = d.VariantId,
                        CreatedByAdminId = admin.UserId,
                        Type = "EXPORT",
                        Quantity = d.Quantity,
                        UnitCost = d.CostPriceAtSale,
                        ReferenceCode = spec.OrderCode,
                        CreatedAt = spec.CreatedAt
                    });

                    if (spec.OrderStatus == "Đã hủy")
                    {
                        context.InventoryTransactions.Add(new InventoryTransactions
                        {
                            VariantId = d.VariantId,
                            CreatedByAdminId = admin.UserId,
                            Type = "RETURN",
                            Quantity = d.Quantity,
                            UnitCost = d.CostPriceAtSale,
                            ReferenceCode = spec.OrderCode,
                            CreatedAt = spec.CreatedAt.AddHours(2)
                        });
                    }
                }

                context.Orders.Add(order);
            }

            if (!context.AuditLogs.Any())
            {
                context.AuditLogs.AddRange(new[]
                {
                    new AuditLogs
                    {
                        AdminUserId = admin.UserId,
                        Module = "Inventory",
                        Action = "IMPORT_INIT",
                        Detail = "Nhập kho đầu kỳ (INIT-2026) cho toàn bộ biến thể sản phẩm đang kinh doanh.",
                        CreatedAt = new DateTime(2026, 1, 10, 9, 0, 0)
                    },
                    new AuditLogs
                    {
                        AdminUserId = admin.UserId,
                        Module = "Products",
                        Action = "CREATE_SKU",
                        Detail = "Khởi tạo danh mục sản phẩm mẫu (iPhone 16 Pro Max, Galaxy S25 Ultra, Dell XPS 13, MacBook Air M3, Anker 65W, Logitech MX 3S).",
                        CreatedAt = new DateTime(2026, 1, 10, 9, 5, 0)
                    },
                    new AuditLogs
                    {
                        AdminUserId = admin.UserId,
                        Module = "Orders",
                        Action = "COMPLETE_ORDER",
                        Detail = "Hoàn tất đối soát VAT & xuất HĐĐT HD-2026-0011 cho đơn ST20261203-UAT03 (32.990.000 ₫).",
                        CreatedAt = new DateTime(2026, 12, 3, 11, 0, 0)
                    },
                    new AuditLogs
                    {
                        AdminUserId = admin.UserId,
                        Module = "Orders",
                        Action = "CANCEL_ORDER",
                        Detail = "Hủy đơn ST20261213-H4 của Phạm Văn Hủy và hoàn kho 01 × LOG-MX3S-GRAPHITE.",
                        CreatedAt = new DateTime(2026, 12, 13, 20, 25, 0)
                    },
                    new AuditLogs
                    {
                        AdminUserId = admin.UserId,
                        Module = "Users",
                        Action = "FLAG_HIGH_CANCEL",
                        Detail = "Đánh dấu theo dõi tài khoản huy.pham@sagetech.vn (1 hoàn tất / 4 hủy — tỉ lệ hủy 80% ≥ 40%).",
                        CreatedAt = new DateTime(2026, 12, 13, 20, 30, 0)
                    },
                    new AuditLogs
                    {
                        AdminUserId = admin.UserId,
                        Module = "Orders",
                        Action = "APPROVE_ORDER",
                        Detail = "Duyệt giao đơn ST20261228-T12P2 của Trần Minh Quân sang trạng thái Đang giao.",
                        CreatedAt = new DateTime(2026, 12, 28, 11, 0, 0)
                    }
                });
            }

            context.SaveChanges();
        }

        private class SeedOrderItem
        {
            public string Sku { get; }
            public int Qty { get; }

            public SeedOrderItem(string sku, int qty)
            {
                Sku = sku;
                Qty = qty;
            }
        }

        private class SeedOrderSpec
        {
            public string OrderCode { get; }
            public DateTime CreatedAt { get; }
            public Users User { get; }
            public string PaymentMethod { get; }
            public string OrderStatus { get; }
            public string PaymentStatus { get; }
            public bool RequireVatInvoice { get; }
            public string TaxCode { get; }
            public string CompanyName { get; }
            public string InvoiceEmail { get; }
            public string InvoiceNo { get; }
            public SeedOrderItem[] Items { get; }

            public SeedOrderSpec(
                string orderCode,
                DateTime createdAt,
                Users user,
                string paymentMethod,
                string orderStatus,
                string paymentStatus,
                bool requireVatInvoice,
                string taxCode,
                string companyName,
                string invoiceEmail,
                string invoiceNo,
                SeedOrderItem[] items)
            {
                OrderCode = orderCode;
                CreatedAt = createdAt;
                User = user;
                PaymentMethod = paymentMethod;
                OrderStatus = orderStatus;
                PaymentStatus = paymentStatus;
                RequireVatInvoice = requireVatInvoice;
                TaxCode = taxCode;
                CompanyName = companyName;
                InvoiceEmail = invoiceEmail;
                InvoiceNo = invoiceNo;
                Items = items;
            }
        }
    }
}
