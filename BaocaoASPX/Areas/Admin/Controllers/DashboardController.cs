using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class DashboardController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index()
        {
            ViewBag.TongSanPham = _db.SanPhams.Count();
            ViewBag.TongDonHang = _db.DonHangs.Count();
            ViewBag.TongNguoiDung = _db.NguoiDungs.Count();
            ViewBag.TongDoanhThu = _db.DonHangs.Select(d => (decimal?)d.TongTien).Sum() ?? 0m;
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
