using System.Web.Mvc;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        // GET: Admin/Users
        // TODO (Ngày 6): Tính tỉ lệ nhận/hủy hàng, khóa/mở, xóa mềm IsDeleted = true, chặn xóa Super Admin
        public ActionResult Index()
        {
            return View();
        }
    }
}
