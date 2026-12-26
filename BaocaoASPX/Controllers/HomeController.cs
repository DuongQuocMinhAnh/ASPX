using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers
{
    public class HomeController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index()
        {
            var sanPhamNoiBat = _db.SanPhams
                .Where(s => s.TrangThai)
                .OrderByDescending(s => s.NgayTao)
                .Take(8)
                .ToList();
            return View(sanPhamNoiBat);
        }

        [ChildActionOnly]
        public ActionResult MenuPartial()
        {
            var danhMucs = _db.DanhMucs.ToList();
            return PartialView("_MenuPartial", danhMucs);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Giới thiệu TechStore - Cửa hàng công nghệ chính hãng.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ với TechStore.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
