using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class CartSummary
    {
        public List<GioHangItem> Items { get; set; } = new List<GioHangItem>();
        public int TotalQuantity { get; set; }
        public decimal TotalBeforeVat { get; set; }
        public decimal TotalVat { get; set; }
        public decimal Vat10 { get; set; }
        public decimal Vat8 { get; set; }
        public decimal TotalInclVat { get; set; }
        public List<string> Warnings { get; set; } = new List<string>();
    }

    public class CartService : IDisposable
    {
        public const string CartSessionKey = "Cart";
        private readonly SageTechDbContext _db = new SageTechDbContext();

        public static List<GioHangItem> GetSessionCart(HttpSessionState session)
        {
            if (session == null)
            {
                return new List<GioHangItem>();
            }
            var cart = session[CartSessionKey] as List<GioHangItem>;
            if (cart == null)
            {
                cart = new List<GioHangItem>();
                session[CartSessionKey] = cart;
            }
            return cart;
        }

        public static void SaveSessionCart(HttpSessionState session, List<GioHangItem> cart)
        {
            if (session == null)
            {
                return;
            }
            session[CartSessionKey] = cart;
            session["CartCount"] = cart.Sum(i => i.Quantity);
        }

        public ServiceResult AddToCart(HttpSessionState session, int variantId, int quantity = 1)
        {
            if (quantity <= 0)
            {
                return ServiceResult.Fail("Số lượng thêm vào giỏ phải lớn hơn 0.");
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
                return ServiceResult.Fail("Biến thể sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");
            }

            if (variant.StockQty <= 0)
            {
                return ServiceResult.Fail(string.Format("Sản phẩm {0} hiện đã hết hàng.", variant.SKU));
            }

            var cart = GetSessionCart(session);
            var existing = cart.FirstOrDefault(i => i.VariantId == variantId);
            int newQty = (existing != null ? existing.Quantity : 0) + quantity;

            if (newQty > variant.StockQty)
            {
                return ServiceResult.Fail(
                    string.Format("Số lượng vượt quá tồn kho hiện có ({0} sản phẩm) cho mã {1}.", variant.StockQty, variant.SKU));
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

            SaveSessionCart(session, cart);
            return ServiceResult.Ok(string.Format("Đã thêm {0} ({1}) vào giỏ hàng.", variant.Products.ProductName, variant.SKU));
        }

        public ServiceResult UpdateQuantity(HttpSessionState session, int variantId, int quantity)
        {
            var cart = GetSessionCart(session);
            var item = cart.FirstOrDefault(i => i.VariantId == variantId);
            if (item == null)
            {
                return ServiceResult.Fail("Không tìm thấy sản phẩm trong giỏ hàng.");
            }

            if (quantity <= 0)
            {
                cart.Remove(item);
                SaveSessionCart(session, cart);
                return ServiceResult.Ok("Đã xóa sản phẩm khỏi giỏ hàng.");
            }

            var variant = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .FirstOrDefault(v => v.VariantId == variantId && v.IsActive && v.Products.IsActive);

            if (variant == null || variant.StockQty <= 0)
            {
                cart.Remove(item);
                SaveSessionCart(session, cart);
                return ServiceResult.Fail("Sản phẩm đã ngừng kinh doanh hoặc hết hàng nên đã được xóa khỏi giỏ.");
            }

            item.StockQty = variant.StockQty;
            item.SalePriceInclVat = variant.SalePriceInclVat;
            item.VatRate = variant.Products.VatRate;

            if (quantity > variant.StockQty)
            {
                SaveSessionCart(session, cart);
                return ServiceResult.Fail(string.Format("Số lượng tối đa còn trong kho cho {0} là {1}.", variant.SKU, variant.StockQty));
            }

            item.Quantity = quantity;
            SaveSessionCart(session, cart);
            return ServiceResult.Ok("Đã cập nhật số lượng giỏ hàng.");
        }

        public ServiceResult Remove(HttpSessionState session, int variantId)
        {
            var cart = GetSessionCart(session);
            var item = cart.FirstOrDefault(i => i.VariantId == variantId);
            if (item != null)
            {
                cart.Remove(item);
                SaveSessionCart(session, cart);
                return ServiceResult.Ok("Đã xóa sản phẩm khỏi giỏ hàng.");
            }
            return ServiceResult.Fail("Không tìm thấy sản phẩm cần xóa.");
        }

        public CartSummary SyncAndSummarize(HttpSessionState session)
        {
            var cart = GetSessionCart(session);
            var summary = new CartSummary { Items = cart };

            if (cart.Count > 0)
            {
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
                        summary.Warnings.Add(string.Format("Mã {0} đã ngừng kinh doanh hoặc hết hàng nên được xóa khỏi giỏ.", item.SKU));
                        continue;
                    }

                    item.ProductId = variant.ProductId;
                    item.SKU = variant.SKU;
                    item.ProductName = variant.Products.ProductName;
                    item.Capacity = variant.Capacity;
                    item.ColorName = variant.ColorName;
                    item.ImageUrl = !string.IsNullOrEmpty(variant.ImageUrl) ? variant.ImageUrl : variant.Products.DefaultImageUrl;
                    item.SalePriceInclVat = variant.SalePriceInclVat;
                    item.VatRate = variant.Products.VatRate;
                    item.StockQty = variant.StockQty;

                    if (item.Quantity > variant.StockQty)
                    {
                        item.Quantity = variant.StockQty;
                        summary.Warnings.Add(string.Format("Mã {0} đã được điều chỉnh về tối đa {1} sản phẩm theo tồn kho.", item.SKU, variant.StockQty));
                    }
                }
            }

            foreach (var item in cart)
            {
                var br = VatHelper.TachVatNguoc(item.LineTotalInclVat, 0m, item.VatRate / 100m);
                summary.TotalBeforeVat += br.DoanhThuTruocThue;
                summary.TotalVat += br.TienVat;
                summary.TotalInclVat += br.TongTienGomVat;
                if (item.VatRate == 10m) summary.Vat10 += br.TienVat;
                else if (item.VatRate == 8m) summary.Vat8 += br.TienVat;
            }

            summary.TotalQuantity = cart.Sum(i => i.Quantity);
            SaveSessionCart(session, cart);
            return summary;
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
