using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class AdminDanhMucController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index()
        {
            ViewBag.ThuongHieus = _db.ThuongHieus.ToList();
            return View(_db.DanhMucs.ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
