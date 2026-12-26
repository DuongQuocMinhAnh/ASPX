using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class AdminSanPhamController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index()
        {
            var sanPhams = _db.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.ThuongHieu)
                .OrderByDescending(s => s.NgayTao)
                .ToList();
            return View(sanPhams);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
