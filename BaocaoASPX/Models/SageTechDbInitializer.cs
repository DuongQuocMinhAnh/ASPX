using System;
using System.Collections.Generic;
using System.Data.Entity;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX.Models
{
    public class SageTechDbInitializer : CreateDatabaseIfNotExists<SageTechDbContext>
    {
        protected override void Seed(SageTechDbContext context)
        {
            // 1. Tài khoản mẫu: 1 Admin + 1 User (băm bằng SecurityHelper dùng chung với Controller)
            var admin = new Users
            {
                FullName = "Quản trị viên SageTech",
                Email = "admin@sagetech.vn",
                PasswordHash = SecurityHelper.HashPassword("Admin@123"),
                Phone = "0901000001",
                Role = "Admin",
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.Now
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
                CreatedAt = DateTime.Now
            };

            context.Users.AddRange(new[] { admin, customer });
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

            context.Brands.AddRange(new[] { apple, samsung, dell, anker });
            context.SaveChanges();

            // 4. Sản phẩm mẫu (ĐT/Laptop VAT 10%, Phụ kiện VAT 8%)
            var iphone = new Products
            {
                ProductName = "iPhone 16 Pro Max",
                Slug = "iphone-16-pro-max",
                CategoryId = catPhone.CategoryId,
                BrandId = apple.BrandId,
                ShortStory = "Khung Titan cấp 5 siêu bền, chip A18 Pro mạnh mẽ cùng nút điều khiển Camera chuyên nghiệp.",
                SpecsJson = "{\"Màn hình\":\"6.9\\\" Super Retina XDR 120Hz\",\"Chip\":\"Apple A18 Pro\",\"Pin\":\"4.685 mAh\"}",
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
                SpecsJson = "{\"Màn hình\":\"6.9\\\" Dynamic AMOLED 2X\",\"Chip\":\"Snapdragon 8 Elite\",\"Pin\":\"5.000 mAh\"}",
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
                SpecsJson = "{\"Màn hình\":\"13.4\\\" FHD+ 120Hz\",\"CPU\":\"Snapdragon X Elite\",\"RAM\":\"16GB LPDDR5x\"}",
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

            var ankerCharger = new Products
            {
                ProductName = "Sạc Anker Nano II GaN 65W",
                Slug = "sac-anker-nano-ii-gan-65w",
                CategoryId = catAccessory.CategoryId,
                BrandId = anker.BrandId,
                ShortStory = "Củ sạc nhanh công nghệ GaN II siêu nhỏ gọn, tương thích điện thoại, tablet và laptop.",
                SpecsJson = "{\"Công suất\":\"65W Max\",\"Cổng\":\"2× USB-C, 1× USB-A\",\"Công nghệ\":\"GaN II\"}",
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

            context.Products.AddRange(new[] { iphone, galaxy, xps, ankerCharger });
            context.SaveChanges();

            base.Seed(context);
        }
    }
}
