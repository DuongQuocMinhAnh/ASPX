using System.Web.Mvc;

namespace BaocaoASPX.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account/Login
        // TODO (Ngày 4): Đăng ký/Đăng nhập bằng SecurityHelper, phân luồng Admin/User
        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult OrderHistory()
        {
            return View();
        }
    }
}
