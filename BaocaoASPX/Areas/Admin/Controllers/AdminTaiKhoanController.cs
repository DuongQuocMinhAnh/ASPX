using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class AdminTaiKhoanController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index()
        {
            return View(_db.NguoiDungs.OrderByDescending(u => u.NgayTao).ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
