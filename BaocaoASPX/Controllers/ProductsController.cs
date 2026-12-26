using System.Web.Mvc;

namespace BaocaoASPX.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Products
        // TODO (Ngày 3): Lọc hãng/danh mục, tìm kiếm, sắp xếp giá bằng LINQ
        public ActionResult Index(int? categoryId, int? brandId, string keyword)
        {
            return View();
        }

        // GET: Products/Details/5
        // TODO (Ngày 3): Trả chi tiết sản phẩm và các biến thể Dung lượng x Màu sắc
        public ActionResult Details(int id)
        {
            return View();
        }
    }
}
