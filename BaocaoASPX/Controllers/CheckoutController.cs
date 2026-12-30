using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.Security;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private const string CartSessionKey = "Cart";
        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: /Checkout
        public ActionResult Index()
        {
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                return SignOutKeepCartAndRedirectToLogin();
            }

            var cart = GetCart();
            if (cart.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            var variantIds = cart.Select(i => i.VariantId).Distinct().ToList();
            var dbVariants = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .Where(v => variantIds.Contains(v.VariantId))
                .ToDictionary(v => v.VariantId);

            decimal totalBeforeVat = 0m;
            decimal totalVat = 0m;
            decimal grandTotal = 0m;

            foreach (var item in cart)
            {
                ProductVariants variant;
                bool available = dbVariants.TryGetValue(item.VariantId, out variant)
                    && variant.IsActive
                    && variant.Products.IsActive
                    && variant.Products.Brands.IsActive
                    && variant.Products.Categories.IsActive;

                if (!available || item.Quantity <= 0 || item.Quantity > variant.StockQty)
                {
                    TempData["Error"] = "Một số sản phẩm trong giỏ hàng đã thay đổi tồn kho hoặc ngừng kinh doanh. Vui lòng kiểm tra lại giỏ hàng.";
                    return RedirectToAction("Index", "Cart");
                }

                item.SKU = variant.SKU;
                item.ProductName = variant.Products.ProductName;
                item.Capacity = variant.Capacity;
                item.ColorName = variant.ColorName;
                item.SalePriceInclVat = variant.SalePriceInclVat;
                item.VatRate = variant.Products.VatRate;
                item.StockQty = variant.StockQty;

                decimal lineTotal = variant.SalePriceInclVat * item.Quantity;
                decimal lineCost = variant.CostPrice * item.Quantity;
                var breakdown = VatHelper.TachVatNguoc(lineTotal, lineCost, variant.Products.VatRate / 100m);

                totalBeforeVat += breakdown.DoanhThuTruocThue;
                totalVat += breakdown.TienVat;
                grandTotal += breakdown.TongTienGomVat;
            }

            ViewBag.CustomerName = currentUser.FullName;
            ViewBag.Phone = currentUser.Phone;
            ViewBag.Email = currentUser.Email;
            ViewBag.TotalQuantity = cart.Sum(i => i.Quantity);
            ViewBag.TotalBeforeVat = totalBeforeVat;
            ViewBag.TotalVat = totalVat;
            ViewBag.GrandTotal = grandTotal;

            return View(cart);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(FormCollection form)
        {
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                return SignOutKeepCartAndRedirectToLogin();
            }

            var cart = GetCart();
            if (cart.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi đặt hàng.";
                return RedirectToAction("Index", "Cart");
            }

            string customerName = (form["customerName"] ?? currentUser.FullName ?? string.Empty).Trim();
            string phone = (form["phone"] ?? currentUser.Phone ?? string.Empty).Trim();
            string address = (form["address"] ?? string.Empty).Trim();
            string rawPaymentMethod = (form["paymentMethod"] ?? "COD").Trim();

            if (string.IsNullOrEmpty(customerName) || customerName.Length < 2 || customerName.Length > 120)
            {
                TempData["Error"] = "Vui lòng nhập họ tên người nhận hợp lệ (từ 2 đến 120 ký tự).";
                return RedirectToAction("Index");
            }
            phone = Regex.Replace(phone, @"[\s\.-]+", string.Empty);
            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                TempData["Error"] = "Số điện thoại người nhận phải gồm 10 chữ số và bắt đầu bằng 0.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrEmpty(address) || address.Length < 5 || address.Length > 300)
            {
                TempData["Error"] = "Vui lòng nhập địa chỉ giao hàng đầy đủ (từ 5 đến 300 ký tự).";
                return RedirectToAction("Index");
            }

            string paymentMethod;
            if (string.Equals(rawPaymentMethod, "COD", StringComparison.OrdinalIgnoreCase))
            {
                paymentMethod = "COD";
            }
            else if (string.Equals(rawPaymentMethod, "VietQR", StringComparison.OrdinalIgnoreCase))
            {
                paymentMethod = "VietQR";
            }
            else
            {
                TempData["Error"] = "Phương thức thanh toán không hợp lệ (chỉ hỗ trợ COD hoặc VietQR).";
                return RedirectToAction("Index");
            }

            bool requireVatInvoice = ParseCheckbox(form["requireVatInvoice"]);
            string taxCode = null;
            string companyName = null;
            string invoiceEmail = null;

            if (requireVatInvoice)
            {
                taxCode = (form["taxCode"] ?? string.Empty).Trim();
                companyName = (form["companyName"] ?? string.Empty).Trim();
                invoiceEmail = (form["invoiceEmail"] ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(taxCode) || !Regex.IsMatch(taxCode, @"^\d{10}(\d{3})?$"))
                {
                    TempData["Error"] = "Mã số thuế phải gồm đúng 10 hoặc 13 chữ số.";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrEmpty(companyName) || companyName.Length > 200)
                {
                    TempData["Error"] = "Vui lòng nhập tên công ty/đơn vị (tối đa 200 ký tự).";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrEmpty(invoiceEmail) || invoiceEmail.Length > 150 || !IsValidEmail(invoiceEmail))
                {
                    TempData["Error"] = "Vui lòng nhập email nhận hóa đơn VAT hợp lệ.";
                    return RedirectToAction("Index");
                }
            }

            // Đọc lại giá bán, giá vốn và thuế suất trực tiếp từ DB (không tin dữ liệu từ client/session)
            var variantIds = cart.Select(i => i.VariantId).Distinct().ToList();
            var dbVariants = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .Where(v => variantIds.Contains(v.VariantId))
                .ToDictionary(v => v.VariantId);

            decimal totalBeforeVat = 0m;
            decimal totalVat = 0m;
            var orderDetails = new List<OrderDetails>();

            foreach (var item in cart)
            {
                ProductVariants variant;
                bool available = dbVariants.TryGetValue(item.VariantId, out variant)
                    && variant.IsActive
                    && variant.Products.IsActive
                    && variant.Products.Brands.IsActive
                    && variant.Products.Categories.IsActive;

                if (!available)
                {
                    TempData["Error"] = $"Sản phẩm {item.SKU} đã ngừng kinh doanh. Vui lòng cập nhật lại giỏ hàng.";
                    return RedirectToAction("Index", "Cart");
                }

                if (item.Quantity <= 0 || item.Quantity > variant.StockQty)
                {
                    TempData["Error"] = $"Sản phẩm {variant.SKU} chỉ còn {variant.StockQty} trong kho. Vui lòng giảm số lượng.";
                    return RedirectToAction("Index", "Cart");
                }

                decimal lineTotalInclVat = variant.SalePriceInclVat * item.Quantity;
                decimal lineCost = variant.CostPrice * item.Quantity;

                // DB lưu VatRate dạng phần trăm (10.00 / 8.00) nên phải chia 100m khi gọi VatHelper
                var breakdown = VatHelper.TachVatNguoc(lineTotalInclVat, lineCost, variant.Products.VatRate / 100m);
                totalBeforeVat += breakdown.DoanhThuTruocThue;
                totalVat += breakdown.TienVat;

                orderDetails.Add(new OrderDetails
                {
                    VariantId = variant.VariantId,
                    SkuSnapshot = Truncate(variant.SKU, 60),
                    ProductNameSnapshot = BuildProductNameSnapshot(variant),
                    Quantity = item.Quantity,
                    UnitPriceInclVatAtSale = variant.SalePriceInclVat,
                    CostPriceAtSale = variant.CostPrice,
                    VatRateAtSale = variant.Products.VatRate
                });
            }

            decimal discountAmount = 0m;
            decimal grandTotal = totalBeforeVat + totalVat - discountAmount;

            var order = new Orders
            {
                OrderCode = GenerateOrderCode(),
                CreatedAt = DateTime.Now,
                UserId = currentUser.UserId,
                CustomerName = customerName,
                Phone = phone,
                Address = address,
                TotalBeforeVat = totalBeforeVat,
                TotalVat = totalVat,
                DiscountAmount = discountAmount,
                GrandTotal = grandTotal,
                PaymentMethod = paymentMethod,
                OrderStatus = "Chờ xác nhận",
                PaymentStatus = paymentMethod == "VietQR" ? "Chờ chuyển khoản" : "Chưa thanh toán",
                RequireVatInvoice = requireVatInvoice,
                TaxCode = taxCode,
                CompanyName = companyName,
                InvoiceEmail = invoiceEmail,
                InvoiceNo = null
            };

            foreach (var detail in orderDetails)
            {
                order.OrderDetails.Add(detail);
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    _db.Orders.Add(order);
                    _db.SaveChanges();

                    // Phương án A: trừ kho nguyên tử ngay khi đặt để chống bán vượt tồn kho + ghi sổ kho InventoryTransactions.
                    foreach (var detail in orderDetails)
                    {
                        int affected = _db.Database.ExecuteSqlCommand(
                            "UPDATE ProductVariants SET StockQty = StockQty - @qty WHERE VariantId = @variantId AND StockQty >= @qty AND IsActive = 1",
                            new SqlParameter("@qty", detail.Quantity),
                            new SqlParameter("@variantId", detail.VariantId));

                        if (affected == 0)
                        {
                            tx.Rollback();
                            TempData["Error"] = $"Sản phẩm {detail.SkuSnapshot} vừa hết hàng hoặc không đủ số lượng. Đơn hàng chưa được tạo.";
                            return RedirectToAction("Index", "Cart");
                        }

                        _db.InventoryTransactions.Add(new InventoryTransactions
                        {
                            VariantId = detail.VariantId,
                            CreatedByAdminId = currentUser.UserId,
                            Type = "EXPORT",
                            Quantity = detail.Quantity, // Luôn dương (>= 1) để khớp Data Annotation bên Model
                            UnitCost = detail.CostPriceAtSale,
                            ReferenceCode = order.OrderCode,
                            CreatedAt = DateTime.Now
                        });
                    }

                    _db.SaveChanges();
                    tx.Commit();
                }
                catch (DbEntityValidationException ex)
                {
                    tx.Rollback();
                    string firstErr = ex.EntityValidationErrors
                        .SelectMany(e => e.ValidationErrors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();
                    TempData["Error"] = firstErr ?? "Dữ liệu đơn hàng không hợp lệ. Vui lòng kiểm tra lại.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    tx.Rollback();
                    TempData["Error"] = "Đã xảy ra lỗi khi lưu đơn hàng. Vui lòng thử lại.";
                    return RedirectToAction("Index");
                }
            }

            Session.Remove(CartSessionKey);
            Session["CartCount"] = 0;

            TempData["Success"] = $"Đặt hàng thành công! Mã đơn của bạn là {order.OrderCode}.";
            return RedirectToAction("OrderSuccess", new { orderCode = order.OrderCode });
        }

        // GET: /Checkout/OrderSuccess
        public ActionResult OrderSuccess(string orderCode)
        {
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                return SignOutKeepCartAndRedirectToLogin();
            }

            if (string.IsNullOrWhiteSpace(orderCode))
            {
                return RedirectToAction("Index", "Home");
            }

            var order = _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderCode == orderCode);

            bool isAdmin = string.Equals(currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentUser.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);

            if (order == null || (order.UserId != currentUser.UserId && !isAdmin))
            {
                return RedirectToAction("Index", "Home");
            }

            bool isVietQr = string.Equals(order.PaymentMethod, "VietQR", StringComparison.OrdinalIgnoreCase);
            ViewBag.OrderCode = order.OrderCode;
            ViewBag.IsVietQR = isVietQr;
            ViewBag.GrandTotal = order.GrandTotal;

            if (isVietQr)
            {
                long amount = (long)Math.Round(order.GrandTotal, 0, MidpointRounding.AwayFromZero);
                string addInfo = Uri.EscapeDataString(order.OrderCode);
                ViewBag.VietQrUrl = $"https://img.vietqr.io/image/MB-0901000001-compact2.png?amount={amount}&addInfo={addInfo}&accountName=SAGETECH";
                ViewBag.BankName = "MB Bank";
                ViewBag.AccountNumber = "0901000001";
                ViewBag.AccountName = "CONG TY SAGETECH";
            }

            return View(order);
        }

        private Users GetCurrentUser()
        {
            string email = (User.Identity.Name ?? string.Empty).Trim().ToLower();
            if (string.IsNullOrEmpty(email))
            {
                return null;
            }

            var user = _db.Users.FirstOrDefault(u => u.Email.ToLower() == email && !u.IsDeleted && u.IsActive);
            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["UserEmail"] = user.Email;
                Session["UserName"] = user.FullName; // Khớp _Layout.cshtml
                Session["FullName"] = user.FullName;
                Session["UserRole"] = user.Role;
                Session["Role"] = user.Role;
            }
            return user;
        }

        private ActionResult SignOutKeepCartAndRedirectToLogin()
        {
            FormsAuthentication.SignOut();
            Session.Remove("UserId");
            Session.Remove("UserEmail");
            Session.Remove("UserName");
            Session.Remove("FullName");
            Session.Remove("UserRole");
            Session.Remove("Role");

            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });
        }

        private List<GioHangItem> GetCart()
        {
            return Session[CartSessionKey] as List<GioHangItem> ?? new List<GioHangItem>();
        }

        private static string GenerateOrderCode()
        {
            string suffix = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            return "ST" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + suffix;
        }

        private static bool ParseCheckbox(string rawValue)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return false;
            }

            return rawValue.Split(',')
                .Select(s => s.Trim())
                .Any(s => string.Equals(s, "true", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(s, "on", StringComparison.OrdinalIgnoreCase)
                    || s == "1");
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var mail = new MailAddress(email);
                return string.Equals(mail.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static string BuildProductNameSnapshot(ProductVariants variant)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(variant.Capacity))
            {
                parts.Add(variant.Capacity.Trim());
            }
            if (!string.IsNullOrWhiteSpace(variant.ColorName))
            {
                parts.Add(variant.ColorName.Trim());
            }

            string name = parts.Count > 0
                ? variant.Products.ProductName + " (" + string.Join(" - ", parts) + ")"
                : variant.Products.ProductName;

            return Truncate(name, 220);
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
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