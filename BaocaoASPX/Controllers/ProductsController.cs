using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index(int? maDanhMuc, int? maThuongHieu, string tuKhoa)
        {
            var query = _db.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.ThuongHieu)
                .Where(s => s.TrangThai);

            if (maDanhMuc.HasValue)
                query = query.Where(s => s.MaDanhMuc == maDanhMuc.Value);

            if (maThuongHieu.HasValue)
                query = query.Where(s => s.MaThuongHieu == maThuongHieu.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(s => s.TenSanPham.Contains(tuKhoa));

            ViewBag.DanhMucs = _db.DanhMucs.ToList();
            ViewBag.ThuongHieus = _db.ThuongHieus.ToList();
            return View(query.OrderByDescending(s => s.NgayTao).ToList());
        }

        public ActionResult ChiTiet(int id)
        {
            var sanPham = _db.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.ThuongHieu)
                .FirstOrDefault(s => s.MaSanPham == id && s.TrangThai);

            if (sanPham == null) return HttpNotFound();
            return View(sanPham);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
