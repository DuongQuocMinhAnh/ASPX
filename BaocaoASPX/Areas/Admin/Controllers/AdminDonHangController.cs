using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class AdminDonHangController : Controller
    {
        private readonly TechStoreDbContext _db = new TechStoreDbContext();

        public ActionResult Index()
        {
            var donHangs = _db.DonHangs
                .Include(d => d.NguoiDung)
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
