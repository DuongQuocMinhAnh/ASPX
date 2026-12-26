using System.Web.Mvc;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class OrdersController : Controller
    {
        // GET: Admin/Orders
        // TODO (Ngày 6): Tìm theo Tên/Mã/SP, sắp xếp Mới/Cũ, duyệt trừ kho / hủy hoàn kho trong Transaction
        public ActionResult Index()
        {
            return View();
        }
    }
}
