using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "Cart";
        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: /Cart
        public ActionResult Index()
        {
            var cart = GetCart();
            var warnings = SyncCartWithDatabase(cart);

            if (warnings.Count > 0)
            {
                TempData["Error"] = string.Join(" ", warnings);
            }

            SaveCart(cart);
            PopulateCartSummaryViewBag(cart);

            return View(cart);
        }

        // POST: /Cart/AddToCart
        [HttpPost]
        public ActionResult AddToCart(int variantId, int quantity = 1)
        {
            if (quantity <= 0)
            {
                return HandleCartResult(false, "Số lượng thêm vào giỏ phải lớn hơn 0.");
            }

            var variant = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .FirstOrDefault(v => v.VariantId == variantId
                    && v.IsActive
                    && v.Products.IsActive
                    && v.Products.Brands.IsActive
                    && v.Products.Categories.IsActive);

            if (variant == null)
            {
                return HandleCartResult(false, "Biến thể sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");
            }

            if (variant.StockQty <= 0)
            {
                return HandleCartResult(false, $"Sản phẩm {variant.SKU} hiện đã hết hàng.");
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(i => i.VariantId == variantId);
            int newQty = (existing != null ? existing.Quantity : 0) + quantity;

            if (newQty > variant.StockQty)
            {
                return HandleCartResult(
                    false,
                    $"Số lượng vượt quá tồn kho hiện có ({variant.StockQty} sản phẩm) cho mã {variant.SKU}.");
            }

            string imageUrl = !string.IsNullOrEmpty(variant.ImageUrl)
                ? variant.ImageUrl
                : variant.Products.DefaultImageUrl;

            if (existing != null)
            {
                existing.ProductId = variant.ProductId;
                existing.SKU = variant.SKU;
                existing.ProductName = variant.Products.ProductName;
                existing.Capacity = variant.Capacity;
                existing.ColorName = variant.ColorName;
                existing.ImageUrl = imageUrl;
                existing.SalePriceInclVat = variant.SalePriceInclVat;
                existing.VatRate = variant.Products.VatRate;
                existing.StockQty = variant.StockQty;
                existing.Quantity = newQty;
            }
            else
            {
                cart.Add(new GioHangItem
                {
                    VariantId = variant.VariantId,
                    ProductId = variant.ProductId,
                    SKU = variant.SKU,
                    ProductName = variant.Products.ProductName,
                    Capacity = variant.Capacity,
                    ColorName = variant.ColorName,
                    ImageUrl = imageUrl,
                    SalePriceInclVat = variant.SalePriceInclVat,
                    VatRate = variant.Products.VatRate,
                    StockQty = variant.StockQty,
                    Quantity = newQty
                });
            }

            SaveCart(cart);
            return HandleCartResult(true, $"Đã thêm {variant.Products.ProductName} ({variant.SKU}) vào giỏ hàng.", cart);
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        public ActionResult UpdateQuantity(int variantId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.VariantId == variantId);

            if (item == null)
            {
                return HandleCartResult(false, "Không tìm thấy sản phẩm trong giỏ hàng.", cart);
            }

            if (quantity <= 0)
            {
                cart.Remove(item);
                SaveCart(cart);
                return HandleCartResult(true, "Đã xóa sản phẩm khỏi giỏ hàng.", cart);
            }

            var variant = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .FirstOrDefault(v => v.VariantId == variantId
                    && v.IsActive
                    && v.Products.IsActive
                    && v.Products.Brands.IsActive
                    && v.Products.Categories.IsActive);

            if (variant == null || variant.StockQty <= 0)
            {
                cart.Remove(item);
                SaveCart(cart);
                return HandleCartResult(false, "Sản phẩm đã ngừng kinh doanh hoặc hết hàng nên đã được xóa khỏi giỏ.", cart);
            }

            item.StockQty = variant.StockQty;
            item.SalePriceInclVat = variant.SalePriceInclVat;
            item.VatRate = variant.Products.VatRate;
            item.ProductName = variant.Products.ProductName;
            item.Capacity = variant.Capacity;
            item.ColorName = variant.ColorName;
            item.ImageUrl = !string.IsNullOrEmpty(variant.ImageUrl)
                ? variant.ImageUrl
                : variant.Products.DefaultImageUrl;

            if (quantity > variant.StockQty)
            {
                SaveCart(cart);
                return HandleCartResult(
                    false,
                    $"Số lượng tối đa còn trong kho cho {variant.SKU} là {variant.StockQty}.",
                    cart);
            }

            item.Quantity = quantity;
            SaveCart(cart);
            return HandleCartResult(true, "Đã cập nhật số lượng giỏ hàng.", cart);
        }

        // POST: /Cart/Remove
        [HttpPost]
        public ActionResult Remove(int variantId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.VariantId == variantId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                return HandleCartResult(true, "Đã xóa sản phẩm khỏi giỏ hàng.", cart);
            }

            return HandleCartResult(false, "Không tìm thấy sản phẩm cần xóa.", cart);
        }

        // Alias giữ tương thích với tên action cũ RemoveFromCart
        [HttpPost]
        public ActionResult RemoveFromCart(int variantId)
        {
            return Remove(variantId);
        }

        // GET: /Cart/GetCartCount
        [HttpGet]
        public ActionResult GetCartCount()
        {
            var cart = GetCart();
            return Json(new { count = cart.Sum(i => i.Quantity) }, JsonRequestBehavior.AllowGet);
        }

        private List<GioHangItem> GetCart()
        {
            var cart = Session[CartSessionKey] as List<GioHangItem>;
            if (cart == null)
            {
                cart = new List<GioHangItem>();
                Session[CartSessionKey] = cart;
            }
            return cart;
        }

        private void SaveCart(List<GioHangItem> cart)
        {
            Session[CartSessionKey] = cart;
            Session["CartCount"] = cart.Sum(i => i.Quantity);
        }

        private List<string> SyncCartWithDatabase(List<GioHangItem> cart)
        {
            var warnings = new List<string>();
            if (cart.Count == 0)
            {
                return warnings;
            }

            var variantIds = cart.Select(i => i.VariantId).Distinct().ToList();
            var dbVariants = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .Where(v => variantIds.Contains(v.VariantId))
                .ToDictionary(v => v.VariantId);

            foreach (var item in cart.ToList())
            {
                ProductVariants variant;
                bool available = dbVariants.TryGetValue(item.VariantId, out variant)
                    && variant.IsActive
                    && variant.Products.IsActive
                    && variant.Products.Brands.IsActive
                    && variant.Products.Categories.IsActive
                    && variant.StockQty > 0;

                if (!available)
                {
                    cart.Remove(item);
                    warnings.Add($"Mã {item.SKU} đã ngừng kinh doanh hoặc hết hàng nên được xóa khỏi giỏ.");
                    continue;
                }

                item.ProductId = variant.ProductId;
                item.SKU = variant.SKU;
                item.ProductName = variant.Products.ProductName;
                item.Capacity = variant.Capacity;
                item.ColorName = variant.ColorName;
                item.ImageUrl = !string.IsNullOrEmpty(variant.ImageUrl)
                    ? variant.ImageUrl
                    : variant.Products.DefaultImageUrl;
                item.SalePriceInclVat = variant.SalePriceInclVat;
                item.VatRate = variant.Products.VatRate;
                item.StockQty = variant.StockQty;

                if (item.Quantity > variant.StockQty)
                {
                    item.Quantity = variant.StockQty;
                    warnings.Add($"Mã {item.SKU} đã được điều chỉnh về tối đa {variant.StockQty} sản phẩm theo tồn kho.");
                }
            }

            return warnings;
        }

        private void PopulateCartSummaryViewBag(List<GioHangItem> cart)
        {
            decimal totalBeforeVat = 0m;
            decimal totalVat = 0m;
            decimal totalInclVat = 0m;

            foreach (var item in cart)
            {
                var breakdown = VatHelper.TachVatNguoc(item.LineTotalInclVat, 0m, item.VatRate / 100m);
                totalBeforeVat += breakdown.DoanhThuTruocThue;
                totalVat += breakdown.TienVat;
                totalInclVat += breakdown.TongTienGomVat;
            }

            ViewBag.TotalQuantity = cart.Sum(i => i.Quantity);
            ViewBag.TotalBeforeVat = totalBeforeVat;
            ViewBag.TotalVat = totalVat;
            ViewBag.TotalInclVat = totalInclVat;
        }

        private ActionResult HandleCartResult(bool success, string message, List<GioHangItem> cart = null)
        {
            var currentCart = cart ?? GetCart();
            if (Request.IsAjaxRequest())
            {
                return Json(new
                {
                    success,
                    message,
                    cartCount = currentCart.Sum(i => i.Quantity),
                    totalInclVat = currentCart.Sum(i => i.LineTotalInclVat)
                });
            }

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction("Index");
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