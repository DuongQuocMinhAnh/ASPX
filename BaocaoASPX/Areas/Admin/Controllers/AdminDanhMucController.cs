using System.Web.Mvc;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class AdminDanhMucController : Controller
    {
        // GET: Admin/AdminDanhMuc
        // Controller kế thừa từ cấu trúc ban đầu, sẽ cập nhật sang SageTech DbContext khi cần
        public ActionResult Index()
        {
            return View();
        }
    }
}
