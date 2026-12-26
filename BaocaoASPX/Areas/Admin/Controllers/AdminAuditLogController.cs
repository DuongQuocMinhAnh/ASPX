using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class AdminAuditLogController : Controller
    {
        // GET: Admin/AdminAuditLog
        // TODO (Ngày 5): Truy xuất danh sách nhật ký thao tác quản trị mới nhất
        public ActionResult Index()
        {
            return View();
        }
    }
}