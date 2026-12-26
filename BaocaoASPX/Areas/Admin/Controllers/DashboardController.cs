using System.Web.Mvc;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Admin/Dashboard
        // TODO (Ngày 5): Truy vấn LINQ GroupBy/Sum, lọc Tháng/Quý/Năm, bóc tách VAT và xuất Excel
        public ActionResult Index()
        {
            return View();
        }
    }
}
