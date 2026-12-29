using System;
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
            Session["FullName"] = user.FullName;
            Session["Role"] = user.Role;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(user.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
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