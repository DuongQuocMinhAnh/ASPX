using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers
{
    public class AccountService : IDisposable
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        public ServiceResult Login(HttpContext context, string email, string password, bool rememberMe)
        {
            string normEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(normEmail) || string.IsNullOrEmpty(password))
            {
                return ServiceResult.Fail("Vui lòng nhập đầy đủ Email và mật khẩu.");
            }

            var user = _db.Users.FirstOrDefault(u => u.Email.ToLower() == normEmail && !u.IsDeleted);
            if (user == null || !SecurityHelper.VerifyPassword(password, user.PasswordHash))
            {
                return ServiceResult.Fail("Email hoặc mật khẩu không chính xác.");
            }

            if (!user.IsActive)
            {
                return ServiceResult.Fail("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
            }

            FormsAuthentication.SetAuthCookie(user.Email, rememberMe);
            AuthHelper.SetUserSession(context, user);

            return ServiceResult.Ok("Đăng nhập thành công.", user.Role);
        }

        public ServiceResult Register(string fullName, string email, string phone, string password, string confirmPassword)
        {
            fullName = (fullName ?? string.Empty).Trim();
            string normEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            phone = Regex.Replace((phone ?? string.Empty).Trim(), @"[\s\.-]+", string.Empty);

            if (fullName.Length < 2 || fullName.Length > 120)
            {
                return ServiceResult.Fail("Họ và tên phải từ 2 đến 120 ký tự.");
            }
            if (!Regex.IsMatch(normEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || normEmail.Length > 150)
            {
                return ServiceResult.Fail("Email không đúng định dạng.");
            }
            if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                return ServiceResult.Fail("Số điện thoại VN phải gồm 10 chữ số và bắt đầu bằng 0.");
            }
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                return ServiceResult.Fail("Mật khẩu phải có ít nhất 6 ký tự.");
            }
            if (password != confirmPassword)
            {
                return ServiceResult.Fail("Xác nhận mật khẩu không khớp.");
            }

            if (_db.Users.Any(u => u.Email.ToLower() == normEmail))
            {
                return ServiceResult.Fail("Email này đã được sử dụng trên hệ thống.");
            }

            try
            {
                _db.Users.Add(new Users
                {
                    FullName = fullName,
                    Email = normEmail,
                    PasswordHash = SecurityHelper.HashPassword(password),
                    Phone = string.IsNullOrEmpty(phone) ? null : phone,
                    Role = "User",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now
                });
                _db.SaveChanges();
                return ServiceResult.Ok("Đăng ký tài khoản thành công. Vui lòng đăng nhập.");
            }
            catch (DbUpdateException)
            {
                return ServiceResult.Fail("Không thể tạo tài khoản (email có thể đã tồn tại).");
            }
        }

        public List<Orders> GetUserOrders(int userId)
        {
            return _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }

        public ServiceResult CancelOrderByUser(int orderId, int userId)
        {
            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    var order = _db.Orders
                        .Include(o => o.OrderDetails)
                        .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId);

                    if (order == null)
                    {
                        return ServiceResult.Fail("Không tìm thấy đơn hàng.");
                    }

                    bool canCancel = string.Equals(order.OrderStatus, "Chờ xác nhận", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(order.OrderStatus, "Pending", StringComparison.OrdinalIgnoreCase);

                    if (!canCancel)
                    {
                        return ServiceResult.Fail("Chỉ có thể hủy đơn hàng ở trạng thái Chờ xác nhận.");
                    }

                    order.OrderStatus = "Đã hủy";

                    foreach (var d in order.OrderDetails)
                    {
                        var variant = _db.ProductVariants.Find(d.VariantId);
                        if (variant != null)
                        {
                            variant.StockQty += d.Quantity;
                            _db.InventoryTransactions.Add(new InventoryTransactions
                            {
                                VariantId = variant.VariantId,
                                CreatedByAdminId = userId,
                                Type = "RETURN",
                                Quantity = d.Quantity,
                                UnitCost = d.CostPriceAtSale,
                                ReferenceCode = order.OrderCode,
                                CreatedAt = DateTime.Now
                            });
                        }
                    }

                    _db.SaveChanges();
                    tx.Commit();
                    return ServiceResult.Ok(string.Format("Đã hủy đơn hàng {0} và hoàn trả tồn kho.", order.OrderCode));
                }
                catch (Exception)
                {
                    tx.Rollback();
                    return ServiceResult.Fail("Có lỗi xảy ra khi hủy đơn hàng. Vui lòng thử lại.");
                }
            }
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
