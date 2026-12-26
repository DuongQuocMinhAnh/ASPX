using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;
using BaocaoASPX.Models.Entities;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _db.NguoiDungs.FirstOrDefault(u => u.Email == model.Email && u.MatKhau == model.MatKhau && u.TrangThai);
            if (user == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            Session["UserId"] = user.MaNguoiDung;
            Session["UserName"] = user.HoTen;
            Session["UserRole"] = user.Role;

            if (user.Role == "Admin")
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_db.NguoiDungs.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng.");
                return View(model);
            }

            var nguoiDung = new NguoiDung
            {
                HoTen = model.HoTen,
                Email = model.Email,
                MatKhau = model.MatKhau,
                SoDienThoai = model.SoDienThoai,
                DiaChi = model.DiaChi,
                Role = "Customer",
                TrangThai = true
            };

            _db.NguoiDungs.Add(nguoiDung);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult LichSuDonHang()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login");
            int userId = (int)Session["UserId"];
            var donHangs = _db.DonHangs
                .Where(d => d.MaNguoiDung == userId)
                .OrderByDescending(d => d.NgayDat)
                .ToList();
            return View(donHangs);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
