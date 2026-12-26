using System.Web.Mvc;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Admin/Products
        // TODO (Ngày 5): Thêm/sửa/xóa SKU, upload ảnh <= 5MB và ghi AuditLogs
        public ActionResult Index()
        {
            return View();
        }
    }
}
