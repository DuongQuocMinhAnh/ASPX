using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class AccountController : Controller
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: /Account/Login
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                ViewBag.Error = GetFirstModelError() ?? "Vui lòng kiểm tra lại thông tin đăng nhập.";
                return View(model);
            }

            string normalizedEmail = (model.Email ?? string.Empty).Trim().ToLower();
            var user = _db.Users.FirstOrDefault(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (user == null || !SecurityHelper.VerifyPassword(model.Password, user.PasswordHash))
            {
                string msg = "Email hoặc mật khẩu không chính xác.";
                ModelState.AddModelError(string.Empty, msg);
                ViewBag.Error = msg;
                return View(model);
            }

            if (!user.IsActive)
            {
                string msg = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.";
                ModelState.AddModelError(string.Empty, msg);
                ViewBag.Error = msg;
                return View(model);
            }

            FormsAuthentication.SetAuthCookie(user.Email, model.RememberMe);

            // Lưu thông tin phiên làm việc (giữ nguyên Session["Cart"] khi đi từ Giỏ hàng -> Checkout)
            Session["UserId"] = user.UserId;
            Session["UserEmail"] = user.Email;
            Session["UserName"] = user.FullName; // Khớp _Layout.cshtml
            Session["FullName"] = user.FullName;
            Session["UserRole"] = user.Role;
            Session["Role"] = user.Role;

            // Theo đặc tả US-U01: Admin đăng nhập tự chuyển về /Admin/Dashboard
            if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(user.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = GetFirstModelError() ?? "Vui lòng kiểm tra lại thông tin đăng ký.";
                return View(model);
            }

            string normalizedEmail = (model.Email ?? string.Empty).Trim().ToLower();

            // Không lọc !u.IsDeleted vì index IX_Users_Email là UNIQUE trên toàn bảng
            bool emailExists = _db.Users.Any(u => u.Email.ToLower() == normalizedEmail);
            if (emailExists)
            {
                string msg = "Email này đã được sử dụng trên hệ thống.";
                ModelState.AddModelError("Email", msg);
                ViewBag.Error = msg;
                return View(model);
            }

            // Lưu ý: Entity Users.cs hiện chưa có cột Address nên chưa lưu model.Address xuống DB.
            var newUser = new Users
            {
                FullName = model.FullName.Trim(),
                Email = normalizedEmail,
                PasswordHash = SecurityHelper.HashPassword(model.Password),
                Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
                Role = "User",
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                DeletedAt = null
            };

            try
            {
                _db.Users.Add(newUser);
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                string msg = "Không thể tạo tài khoản (email có thể đã tồn tại).";
                ModelState.AddModelError(string.Empty, msg);
                ViewBag.Error = msg;
                return View(model);
            }

            TempData["Success"] = "Đăng ký tài khoản thành công. Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // GET: /Account/Logout
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/OrderHistory
        [Authorize]
        public ActionResult OrderHistory()
        {
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Login", new { returnUrl = Url.Action("OrderHistory", "Account") });
            }

            var orders = _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .Where(o => o.UserId == currentUser.UserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        // POST: /Account/CancelOrder
        // User chỉ được tự hủy đơn khi trạng thái còn "Chờ xác nhận" -> hoàn kho và ghi sổ kho trong Transaction
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelOrder(int orderId)
        {
            var currentUser = GetCurrentUser();
            if (currentUser == null)
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Login");
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    var order = _db.Orders
                        .Include(o => o.OrderDetails)
                        .FirstOrDefault(o => o.OrderId == orderId && o.UserId == currentUser.UserId);

                    if (order == null)
                    {
                        TempData["Error"] = "Không tìm thấy đơn hàng.";
                        return RedirectToAction("OrderHistory");
                    }

                    bool canCancel = string.Equals(order.OrderStatus, "Chờ xác nhận", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(order.OrderStatus, "Pending", StringComparison.OrdinalIgnoreCase);

                    if (!canCancel)
                    {
                        TempData["Error"] = "Chỉ có thể hủy đơn hàng ở trạng thái Chờ xác nhận.";
                        return RedirectToAction("OrderHistory");
                    }

                    order.OrderStatus = "Đã hủy";

                    foreach (var detail in order.OrderDetails)
                    {
                        var variant = _db.ProductVariants.Find(detail.VariantId);
                        if (variant != null)
                        {
                            variant.StockQty += detail.Quantity;

                            _db.InventoryTransactions.Add(new InventoryTransactions
                            {
                                VariantId = variant.VariantId,
                                CreatedByAdminId = currentUser.UserId,
                                Type = "RETURN",
                                Quantity = detail.Quantity, // Luôn dương (>= 1) để khớp Data Annotation bên Model
                                UnitCost = detail.CostPriceAtSale,
                                ReferenceCode = order.OrderCode,
                                CreatedAt = DateTime.Now
                            });
                        }
                    }

                    _db.SaveChanges();
                    tx.Commit();
                    TempData["Success"] = $"Đã hủy đơn hàng {order.OrderCode} và hoàn trả tồn kho.";
                }
                catch (Exception)
                {
                    tx.Rollback();
                    TempData["Error"] = "Có lỗi xảy ra khi hủy đơn hàng. Vui lòng thử lại.";
                }
            }

            return RedirectToAction("OrderHistory");
        }

        private Users GetCurrentUser()
        {
            string email = (User != null && User.Identity != null ? User.Identity.Name : string.Empty).Trim().ToLower();
            if (string.IsNullOrEmpty(email))
            {
                return null;
            }

            var user = _db.Users.FirstOrDefault(u => u.Email.ToLower() == email && !u.IsDeleted && u.IsActive);
            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["UserEmail"] = user.Email;
                Session["UserName"] = user.FullName;
                Session["FullName"] = user.FullName;
                Session["UserRole"] = user.Role;
                Session["Role"] = user.Role;
            }
            return user;
        }

        private string GetFirstModelError()
        {
            return ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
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