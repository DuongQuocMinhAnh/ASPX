using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class GioHangController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();
        private const string CartSessionKey = "GioHang";

        private List<GioHangItem> LayGioHang()
        {
            var gioHang = Session[CartSessionKey] as List<GioHangItem>;
            if (gioHang == null)
            {
                gioHang = new List<GioHangItem>();
                Session[CartSessionKey] = gioHang;
            }
            return gioHang;
        }

        public ActionResult Index()
        {
            var gioHang = LayGioHang();
            ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
            return View(gioHang);
        }

        [HttpPost]
        public ActionResult ThemVaoGio(int maSanPham, int soLuong = 1)
        {
            var sanPham = _db.SanPhams.Find(maSanPham);
            if (sanPham == null) return HttpNotFound();

            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(x => x.MaSanPham == maSanPham);
            if (item == null)
            {
                gioHang.Add(new GioHangItem
                {
                    MaSanPham = sanPham.MaSanPham,
                    TenSanPham = sanPham.TenSanPham,
                    HinhAnh = sanPham.HinhAnh,
                    DonGia = sanPham.GiaKhuyenMai ?? sanPham.Gia,
                    SoLuong = soLuong
                });
            }
            else
            {
                item.SoLuong += soLuong;
            }

            return RedirectToAction("Index");
        }

        public ActionResult XoaKhoiGio(int maSanPham)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(x => x.MaSanPham == maSanPham);
            if (item != null) gioHang.Remove(item);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
