using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web.SessionState;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class CheckoutService : IDisposable
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        public ServiceResult PlaceOrder(
            HttpSessionState session,
            Users currentUser,
            string customerName,
            string phone,
            string address,
            string paymentMethod,
            bool requireVatInvoice,
            string companyName,
            string taxCode,
            string invoiceEmail)
        {
            var cart = CartService.GetSessionCart(session);
            if (cart.Count == 0)
            {
                return ServiceResult.Fail("Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi đặt hàng.");
            }

            customerName = (customerName ?? string.Empty).Trim();
            phone = Regex.Replace((phone ?? string.Empty).Trim(), @"[\s\.-]+", string.Empty);
            address = (address ?? string.Empty).Trim();

            if (customerName.Length < 2 || customerName.Length > 120)
            {
                return ServiceResult.Fail("Vui lòng nhập họ tên người nhận hợp lệ (từ 2 đến 120 ký tự).");
            }
            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                return ServiceResult.Fail("Số điện thoại người nhận phải gồm 10 chữ số và bắt đầu bằng 0.");
            }
            if (address.Length < 5 || address.Length > 300)
            {
                return ServiceResult.Fail("Vui lòng nhập địa chỉ giao hàng đầy đủ (từ 5 đến 300 ký tự).");
            }

            string method = string.Equals(paymentMethod, "VietQR", StringComparison.OrdinalIgnoreCase) ? "VietQR" : "COD";
            string finalTax = null;
            string finalCompany = null;
            string finalInvEmail = null;

            if (requireVatInvoice)
            {
                finalCompany = (companyName ?? string.Empty).Trim();
                finalTax = (taxCode ?? string.Empty).Trim();
                finalInvEmail = (invoiceEmail ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(finalCompany) || finalCompany.Length > 200)
                {
                    return ServiceResult.Fail("Vui lòng nhập tên doanh nghiệp (tối đa 200 ký tự).");
                }
                if (!Regex.IsMatch(finalTax, @"^\d{10}(\d{3})?$"))
                {
                    return ServiceResult.Fail("Mã số thuế phải gồm đúng 10 hoặc 13 chữ số.");
                }
                if (!IsValidEmail(finalInvEmail) || finalInvEmail.Length > 150)
                {
                    return ServiceResult.Fail("Vui lòng nhập email nhận hóa đơn VAT hợp lệ.");
                }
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
            var details = new List<OrderDetails>();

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
                    return ServiceResult.Fail(string.Format("Sản phẩm {0} đã ngừng kinh doanh. Vui lòng cập nhật lại giỏ hàng.", item.SKU));
                }

                if (item.Quantity <= 0 || item.Quantity > variant.StockQty)
                {
                    return ServiceResult.Fail(string.Format("Sản phẩm {0} chỉ còn {1} trong kho. Vui lòng giảm số lượng.", variant.SKU, variant.StockQty));
                }

                var br = VatHelper.TachVatNguoc(variant.SalePriceInclVat * item.Quantity, variant.CostPrice * item.Quantity, variant.Products.VatRate / 100m);
                totalBeforeVat += br.DoanhThuTruocThue;
                totalVat += br.TienVat;

                string suffix = string.Join(" - ", new[] { variant.Capacity, variant.ColorName }.Where(x => !string.IsNullOrWhiteSpace(x)));
                string snapName = string.IsNullOrEmpty(suffix)
                    ? variant.Products.ProductName
                    : variant.Products.ProductName + " (" + suffix + ")";
                if (snapName.Length > 220) snapName = snapName.Substring(0, 220);

                details.Add(new OrderDetails
                {
                    VariantId = variant.VariantId,
                    SkuSnapshot = variant.SKU.Length <= 60 ? variant.SKU : variant.SKU.Substring(0, 60),
                    ProductNameSnapshot = snapName,
                    Quantity = item.Quantity,
                    UnitPriceInclVatAtSale = variant.SalePriceInclVat,
                    CostPriceAtSale = variant.CostPrice,
                    VatRateAtSale = variant.Products.VatRate
                });
            }

            string orderCode = "ST" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
            var order = new Orders
            {
                OrderCode = orderCode,
                CreatedAt = DateTime.Now,
                UserId = currentUser.UserId,
                CustomerName = customerName,
                Phone = phone,
                Address = address,
                TotalBeforeVat = totalBeforeVat,
                TotalVat = totalVat,
                DiscountAmount = 0m,
                GrandTotal = totalBeforeVat + totalVat,
                PaymentMethod = method,
                OrderStatus = "Chờ xác nhận",
                PaymentStatus = method == "VietQR" ? "Chờ chuyển khoản" : "Chưa thanh toán",
                RequireVatInvoice = requireVatInvoice,
                TaxCode = finalTax,
                CompanyName = finalCompany,
                InvoiceEmail = finalInvEmail,
                InvoiceNo = null
            };

            foreach (var d in details)
            {
                order.OrderDetails.Add(d);
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    _db.Orders.Add(order);
                    _db.SaveChanges();

                    foreach (var d in details)
                    {
                        int affected = _db.Database.ExecuteSqlCommand(
                            "UPDATE ProductVariants SET StockQty = StockQty - @qty WHERE VariantId = @variantId AND StockQty >= @qty AND IsActive = 1",
                            new SqlParameter("@qty", d.Quantity),
                            new SqlParameter("@variantId", d.VariantId));

                        if (affected == 0)
                        {
                            tx.Rollback();
                            return ServiceResult.Fail(string.Format("Sản phẩm {0} vừa hết hàng hoặc không đủ số lượng.", d.SkuSnapshot));
                        }

                        _db.InventoryTransactions.Add(new InventoryTransactions
                        {
                            VariantId = d.VariantId,
                            CreatedByAdminId = currentUser.UserId,
                            Type = "EXPORT",
                            Quantity = d.Quantity,
                            UnitCost = d.CostPriceAtSale,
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
                    string firstErr = ex.EntityValidationErrors.SelectMany(e => e.ValidationErrors).Select(e => e.ErrorMessage).FirstOrDefault();
                    return ServiceResult.Fail(firstErr ?? "Dữ liệu đơn hàng không hợp lệ.");
                }
                catch (Exception)
                {
                    tx.Rollback();
                    return ServiceResult.Fail("Đã xảy ra lỗi khi lưu đơn hàng. Vui lòng thử lại.");
                }
            }

            session.Remove(CartService.CartSessionKey);
            session["CartCount"] = 0;

            return ServiceResult.Ok("Đặt hàng thành công!", order.OrderCode);
        }

        public Orders GetOrderByCodeForUser(string orderCode, Users currentUser)
        {
            if (string.IsNullOrWhiteSpace(orderCode) || currentUser == null)
            {
                return null;
            }

            var order = _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderCode == orderCode);

            if (order == null)
            {
                return null;
            }

            if (order.UserId != currentUser.UserId && !AuthHelper.IsAdminRole(currentUser.Role))
            {
                return null;
            }

            return order;
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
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

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
