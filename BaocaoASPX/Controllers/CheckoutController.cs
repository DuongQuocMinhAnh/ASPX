using System.Web.Mvc;

namespace BaocaoASPX.Controllers
{
    public class CheckoutController : Controller
    {
        // GET: Checkout
        // TODO (Ngày 3): Gắn [Authorize], giữ nguyên giỏ khi chuyển đăng nhập, bóc tách VAT ngược, lưu đơn và trừ kho
        public ActionResult Index()
        {
            return View();
        }
    }
}
