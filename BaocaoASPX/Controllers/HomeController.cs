using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers
{
    public class HomeController : Controller
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: Home
        public ActionResult Index()
        {
            var categories = _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryId)
                .ToList();

            var brands = _db.Brands
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.BrandId)
                .ToList();

            var featuredProducts = _db.Products
                .AsNoTracking()
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Include(p => p.ProductVariants)
                .Where(p => p.IsActive
                    && p.Brands.IsActive
                    && p.Categories.IsActive
                    && p.ProductVariants.Any(v => v.IsActive))
                .OrderBy(p => p.ProductId)
                .ToList();

            foreach (var product in featuredProducts)
            {
                product.ProductVariants = product.ProductVariants
                    .Where(v => v.IsActive)
                    .OrderBy(v => v.SalePriceInclVat)
                    .ToList();
            }

            ViewBag.Categories = categories;
            ViewBag.Brands = brands;
            ViewBag.FeaturedProducts = featuredProducts;

            return View(featuredProducts);
        }

        [ChildActionOnly]
        public ActionResult MenuPartial()
        {
            var categories = _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryId)
                .ToList();

            return PartialView("_MenuPartial", categories);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Giới thiệu SageTech - Cửa hàng công nghệ chính hãng.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ với SageTech.";
            return View();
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