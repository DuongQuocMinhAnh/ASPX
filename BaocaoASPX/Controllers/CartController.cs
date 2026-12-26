using System.Web.Mvc;

namespace BaocaoASPX.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart
        // TODO (Ngày 4): Lưu Session["Cart"] theo VariantId, chặn vượt tồn kho
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddToCart(int variantId, int quantity = 1)
        {
            return RedirectToAction("Index");
        }

        public ActionResult RemoveFromCart(int variantId)
        {
            return RedirectToAction("Index");
        }
    }
}
