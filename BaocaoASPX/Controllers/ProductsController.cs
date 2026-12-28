using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers
{
    public class ProductsController : Controller
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: /Products
        // Hỗ trợ lọc danh mục, hãng, khoảng giá, từ khóa (tên/hãng/danh mục/SKU), sắp xếp và phân trang
        public ActionResult Index(
            string category = null,
            string brand = null,
            string keyword = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string sort = "default",
            int page = 1,
            int pageSize = 12)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 48) pageSize = 12;

            IQueryable<Products> query = _db.Products
                .AsNoTracking()
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Include(p => p.ProductVariants)
                .Where(p => p.IsActive
                    && p.Brands.IsActive
                    && p.Categories.IsActive
                    && p.ProductVariants.Any(v => v.IsActive));

            // 1. Lọc theo danh mục (Slug: PHONE / LAPTOP / ACCESSORY hoặc tên danh mục)
            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string catKey = category.Trim().ToLower();
                query = query.Where(p =>
                    p.Categories.Slug.ToLower() == catKey ||
                    p.Categories.Name.ToLower() == catKey);
            }

            // 2. Lọc theo thương hiệu (Apple, Samsung, Dell, Anker)
            if (!string.IsNullOrWhiteSpace(brand) && !brand.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string brandKey = brand.Trim().ToLower();
                query = query.Where(p => p.Brands.BrandName.ToLower() == brandKey);
            }

            // 3. Tìm kiếm từ khóa trong tên SP, hãng, danh mục hoặc mã SKU biến thể
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string key = keyword.Trim().ToLower();
                query = query.Where(p =>
                    p.ProductName.ToLower().Contains(key) ||
                    p.Brands.BrandName.ToLower().Contains(key) ||
                    p.Categories.Name.ToLower().Contains(key) ||
                    p.ProductVariants.Any(v => v.IsActive && v.SKU.ToLower().Contains(key)));
            }

            // 4. Lọc theo khoảng giá đã gồm VAT
            if (minPrice.HasValue)
            {
                decimal min = minPrice.Value;
                query = query.Where(p => p.ProductVariants.Any(v => v.IsActive && v.SalePriceInclVat >= min));
            }

            if (maxPrice.HasValue)
            {
                decimal max = maxPrice.Value;
                query = query.Where(p => p.ProductVariants.Any(v => v.IsActive && v.SalePriceInclVat <= max));
            }

            // 5. Đếm tổng bản ghi trước khi phân trang
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // 6. Sắp xếp (bắt buộc gọi OrderBy trước Skip/Take trong EF6)
            switch ((sort ?? "default").Trim().ToLower())
            {
                case "price-asc":
                case "price_asc":
                    query = query
                        .OrderBy(p => p.ProductVariants.Where(v => v.IsActive).Min(v => (decimal?)v.SalePriceInclVat))
                        .ThenBy(p => p.ProductId);
                    break;

                case "price-desc":
                case "price_desc":
                    query = query
                        .OrderByDescending(p => p.ProductVariants.Where(v => v.IsActive).Max(v => (decimal?)v.SalePriceInclVat))
                        .ThenBy(p => p.ProductId);
                    break;

                case "name-asc":
                    query = query.OrderBy(p => p.ProductName);
                    break;

                case "newest":
                    query = query.OrderByDescending(p => p.ProductId);
                    break;

                default:
                    query = query.OrderBy(p => p.ProductId);
                    break;
            }

            // 7. Phân trang bằng Skip/Take rồi nạp dữ liệu
            var products = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // EF6 không hỗ trợ .Where() bên trong .Include() nên lọc & sắp xếp biến thể active sau ToList()
            foreach (var product in products)
            {
                product.ProductVariants = product.ProductVariants
                    .Where(v => v.IsActive)
                    .OrderBy(v => v.SalePriceInclVat)
                    .ToList();
            }

            ViewBag.Categories = _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryId)
                .ToList();

            ViewBag.Brands = _db.Brands
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.BrandId)
                .ToList();

            ViewBag.CurrentCategory = category;
            ViewBag.CurrentBrand = brand;
            ViewBag.CurrentKeyword = keyword;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.CurrentSort = sort;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        // GET: /Products/Details/1?variantId=2  (hoặc ?v=1 theo chỉ số biến thể từ trang chủ)
        public ActionResult Details(int? id, int? variantId = null, int? v = null)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var product = _db.Products
                .AsNoTracking()
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Include(p => p.ProductVariants)
                .FirstOrDefault(p => p.ProductId == id.Value
                    && p.IsActive
                    && p.Brands.IsActive
                    && p.Categories.IsActive);

            if (product == null)
            {
                return HttpNotFound();
            }

            var activeVariants = product.ProductVariants
                .Where(x => x.IsActive)
                .OrderBy(x => x.SalePriceInclVat)
                .ToList();

            if (!activeVariants.Any())
            {
                return HttpNotFound();
            }

            product.ProductVariants = activeVariants;

            ProductVariants selectedVariant = null;
            if (variantId.HasValue)
            {
                selectedVariant = activeVariants.FirstOrDefault(x => x.VariantId == variantId.Value);
            }
            else if (v.HasValue)
            {
                selectedVariant = (v.Value >= 0 && v.Value < activeVariants.Count ? activeVariants[v.Value] : null)
                    ?? activeVariants.FirstOrDefault(x => x.VariantId == v.Value);
            }

            if (selectedVariant == null)
            {
                selectedVariant = activeVariants.First();
            }

            // Lưu ý: VatRate trong DB lưu dạng % (10.00 / 8.00) nên phải chia 100m khi gọi VatHelper
            var vat = VatHelper.TachVatNguoc(selectedVariant.SalePriceInclVat, 0m, product.VatRate / 100m);

            var relatedProducts = _db.Products
                .AsNoTracking()
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Include(p => p.ProductVariants)
                .Where(p => p.IsActive
                    && p.ProductId != product.ProductId
                    && p.CategoryId == product.CategoryId
                    && p.Brands.IsActive
                    && p.Categories.IsActive
                    && p.ProductVariants.Any(x => x.IsActive))
                .OrderBy(p => p.ProductId)
                .Take(4)
                .ToList();

            foreach (var rp in relatedProducts)
            {
                rp.ProductVariants = rp.ProductVariants
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.SalePriceInclVat)
                    .ToList();
            }

            ViewBag.SelectedVariant = selectedVariant;
            ViewBag.Capacities = activeVariants
                .Select(x => x.Capacity)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .ToList();
            ViewBag.Colors = activeVariants
                .GroupBy(x => new { x.ColorName, x.ColorHex })
                .Select(g => g.First())
                .ToList();
            ViewBag.PriceBeforeVat = vat.DoanhThuTruocThue;
            ViewBag.VatAmount = vat.TienVat;
            ViewBag.RelatedProducts = relatedProducts;

            return View(product);
        }

        // GET: /Products/GetVariant?productId=1&capacity=512GB&color=Titan%20Đen
        // Phục vụ đổi biến thể Dung lượng × Màu sắc động (không trả CostPrice/Lãi gộp ra phía khách)
        [HttpGet]
        public ActionResult GetVariant(int productId, string capacity = null, string color = null)
        {
            var variantsQuery = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Where(v => v.ProductId == productId && v.IsActive && v.Products.IsActive);

            if (!string.IsNullOrWhiteSpace(capacity))
            {
                string cap = capacity.Trim().ToLower();
                variantsQuery = variantsQuery.Where(v => v.Capacity != null && v.Capacity.ToLower() == cap);
            }

            if (!string.IsNullOrWhiteSpace(color))
            {
                string col = color.Trim().ToLower();
                variantsQuery = variantsQuery.Where(v => v.ColorName != null && v.ColorName.ToLower() == col);
            }

            var variant = variantsQuery.OrderBy(v => v.SalePriceInclVat).FirstOrDefault();
            if (variant == null)
            {
                return Json(new { success = false, message = "Không tìm thấy biến thể phù hợp." }, JsonRequestBehavior.AllowGet);
            }

            var vat = VatHelper.TachVatNguoc(variant.SalePriceInclVat, 0m, variant.Products.VatRate / 100m);

            return Json(new
            {
                success = true,
                data = new
                {
                    variant.VariantId,
                    variant.ProductId,
                    variant.SKU,
                    variant.Capacity,
                    variant.ColorName,
                    variant.ColorHex,
                    variant.TintHex,
                    variant.SalePriceInclVat,
                    variant.StockQty,
                    variant.ImageUrl,
                    VatRate = variant.Products.VatRate,
                    PriceBeforeVat = vat.DoanhThuTruocThue,
                    VatAmount = vat.TienVat
                }
            }, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}