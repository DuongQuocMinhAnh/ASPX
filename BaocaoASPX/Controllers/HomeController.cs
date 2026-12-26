using System.Web.Mvc;

namespace BaocaoASPX.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        // TODO (Ngày 3): Lấy danh sách sản phẩm nổi bật bằng LINQ từ SageTech DbContext
        public ActionResult Index()
        {
            return View();
        }

        [ChildActionOnly]
        public ActionResult MenuPartial()
        {
            return PartialView("_MenuPartial");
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
    }
}
