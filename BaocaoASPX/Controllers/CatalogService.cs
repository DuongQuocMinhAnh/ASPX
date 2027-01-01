using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Script.Serialization;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }

        public static ServiceResult Ok(string message = null, string data = null)
        {
            return new ServiceResult { Success = true, Message = message, Data = data };
        }

        public static ServiceResult Fail(string message)
        {
            return new ServiceResult { Success = false, Message = message };
        }
    }

    public class CatalogService : IDisposable
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        public List<Categories> GetActiveCategories()
        {
            return _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryId)
                .ToList();
        }

        public List<Brands> GetActiveBrands()
        {
            return _db.Brands
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.BrandId)
                .ToList();
        }

        public List<Products> GetProducts(
            string category = null,
            string brand = null,
            string keyword = null,
            string sort = "default",
            int page = 1,
            int pageSize = 24)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 48) pageSize = 24;

            IQueryable<Products> query = _db.Products
                .AsNoTracking()
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Include(p => p.ProductVariants)
                .Where(p => p.IsActive
                    && p.Brands.IsActive
                    && p.Categories.IsActive
                    && p.ProductVariants.Any(v => v.IsActive));

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string catKey = category.Trim().ToLowerInvariant();
                string altKey = NormalizeCategoryAlias(catKey);
                query = query.Where(p =>
                    p.Categories.Slug.ToLower() == catKey ||
                    p.Categories.Slug.ToLower() == altKey ||
                    p.Categories.Name.ToLower() == catKey);
            }

            if (!string.IsNullOrWhiteSpace(brand) && !brand.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string brandKey = brand.Trim().ToLowerInvariant();
                query = query.Where(p => p.Brands.BrandName.ToLower() == brandKey);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string key = keyword.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    p.ProductName.ToLower().Contains(key) ||
                    p.Brands.BrandName.ToLower().Contains(key) ||
                    p.Categories.Name.ToLower().Contains(key) ||
                    p.ProductVariants.Any(v => v.IsActive && v.SKU.ToLower().Contains(key)));
            }

            switch ((sort ?? "default").Trim().ToLowerInvariant())
            {
                case "price-asc":
                    query = query
                        .OrderBy(p => p.ProductVariants.Where(v => v.IsActive).Min(v => (decimal?)v.SalePriceInclVat))
                        .ThenBy(p => p.ProductId);
                    break;
                case "price-desc":
                    query = query
                        .OrderByDescending(p => p.ProductVariants.Where(v => v.IsActive).Min(v => (decimal?)v.SalePriceInclVat))
                        .ThenBy(p => p.ProductId);
                    break;
                case "newest":
                    query = query.OrderByDescending(p => p.ProductId);
                    break;
                default:
                    query = query.OrderBy(p => p.ProductId);
                    break;
            }

            var list = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            foreach (var p in list)
            {
                p.ProductVariants = p.ProductVariants
                    .Where(v => v.IsActive)
                    .OrderBy(v => v.SalePriceInclVat)
                    .ToList();
            }

            return list;
        }

        public Products GetProductDetail(int productId)
        {
            var product = _db.Products
                .AsNoTracking()
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Include(p => p.ProductVariants)
                .FirstOrDefault(p => p.ProductId == productId
                    && p.IsActive
                    && p.Brands.IsActive
                    && p.Categories.IsActive);

            if (product == null)
            {
                return null;
            }

            product.ProductVariants = product.ProductVariants
                .Where(v => v.IsActive)
                .OrderBy(v => v.SalePriceInclVat)
                .ToList();

            return product.ProductVariants.Count > 0 ? product : null;
        }

        public object GetVariantDto(int productId, string capacity, string color)
        {
            var q = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Where(v => v.ProductId == productId && v.IsActive && v.Products.IsActive);

            if (!string.IsNullOrWhiteSpace(capacity))
            {
                string cap = capacity.Trim().ToLowerInvariant();
                q = q.Where(v => v.Capacity != null && v.Capacity.ToLower() == cap);
            }

            if (!string.IsNullOrWhiteSpace(color))
            {
                string col = color.Trim().ToLowerInvariant();
                q = q.Where(v => v.ColorName != null && v.ColorName.ToLower() == col);
            }

            var vSel = q.OrderBy(v => v.SalePriceInclVat).FirstOrDefault();
            if (vSel == null)
            {
                return null;
            }

            var vat = VatHelper.TachVatNguoc(vSel.SalePriceInclVat, 0m, vSel.Products.VatRate / 100m);
            return new
            {
                vSel.VariantId,
                vSel.ProductId,
                vSel.SKU,
                vSel.Capacity,
                vSel.ColorName,
                vSel.ColorHex,
                vSel.TintHex,
                vSel.SalePriceInclVat,
                vSel.StockQty,
                vSel.ImageUrl,
                VatRate = vSel.Products.VatRate,
                PriceBeforeVat = vat.DoanhThuTruocThue,
                VatAmount = vat.TienVat
            };
        }

        public static Dictionary<string, string> ParseSpecs(string specsJson)
        {
            var result = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(specsJson))
            {
                return result;
            }

            try
            {
                var serializer = new JavaScriptSerializer();
                var dict = serializer.Deserialize<Dictionary<string, object>>(specsJson);
                if (dict != null)
                {
                    foreach (var kv in dict)
                    {
                        result[kv.Key] = kv.Value != null ? kv.Value.ToString() : string.Empty;
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua JSON lỗi nếu có
            }

            return result;
        }

        public static string BuildProductsJson(List<Products> products)
        {
            var serializer = new JavaScriptSerializer();
            var items = products.Select(p =>
            {
                var specs = ParseSpecs(p.SpecsJson);
                string slugLower = (p.Categories != null && p.Categories.Slug != null ? p.Categories.Slug : string.Empty).ToLowerInvariant();
                string artType = (slugLower.Contains("laptop")) ? "LAPTOP"
                    : (slugLower.Contains("phu-kien") || slugLower.Contains("accessory")) ? "ACCESSORY"
                    : "PHONE";

                return new
                {
                    id = p.ProductId,
                    name = p.ProductName,
                    slug = p.Slug,
                    category = artType,
                    categorySlug = p.Categories != null ? p.Categories.Slug : string.Empty,
                    catLabel = p.Categories != null ? p.Categories.Name : string.Empty,
                    brand = p.Brands != null ? p.Brands.BrandName : string.Empty,
                    vatRate = p.VatRate,
                    warranty = string.IsNullOrWhiteSpace(p.WarrantyText) ? "12 tháng chính hãng" : p.WarrantyText,
                    story = string.IsNullOrWhiteSpace(p.ShortStory) ? "Thiết bị công nghệ tuyển chọn chính hãng tại SageTech." : p.ShortStory,
                    tintHex = string.IsNullOrWhiteSpace(p.TintHex) ? "#5E4634" : p.TintHex,
                    image = p.DefaultImageUrl,
                    specs,
                    variants = p.ProductVariants.Select(v => new
                    {
                        variantId = v.VariantId,
                        sku = v.SKU,
                        cap = string.IsNullOrWhiteSpace(v.Capacity) ? "Tiêu chuẩn" : v.Capacity,
                        color = string.IsNullOrWhiteSpace(v.ColorName) ? "Mặc định" : v.ColorName,
                        hex = string.IsNullOrWhiteSpace(v.ColorHex) ? "#8B6B4F" : v.ColorHex,
                        tintHex = string.IsNullOrWhiteSpace(v.TintHex) ? (string.IsNullOrWhiteSpace(p.TintHex) ? "#5E4634" : p.TintHex) : v.TintHex,
                        price = v.SalePriceInclVat,
                        stock = v.StockQty,
                        image = !string.IsNullOrWhiteSpace(v.ImageUrl) ? v.ImageUrl : p.DefaultImageUrl
                    }).ToList()
                };
            }).ToList();

            string json = serializer.Serialize(items);
            return json
                .Replace("<", "\\u003c")
                .Replace(">", "\\u003e")
                .Replace("&", "\\u0026")
                .Replace("\u2028", "\\u2028")
                .Replace("\u2029", "\\u2029");
        }

        private static string NormalizeCategoryAlias(string slugLower)
        {
            switch (slugLower)
            {
                case "phone": return "dien-thoai";
                case "dien-thoai": return "phone";
                case "accessory": return "phu-kien";
                case "phu-kien": return "accessory";
                default: return slugLower;
            }
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}