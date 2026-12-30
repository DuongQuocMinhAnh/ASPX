using System;
using System.IO;
using System.Linq;
using System.Web.UI;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX.Admin
{
    public partial class AdminMaster : MasterPage
    {
        public Users CurrentAdmin { get; private set; }
        public string ActivePage { get; private set; } = string.Empty;
        public int PendingOrderBadge { get; private set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            // Chặn Guest & User thường truy cập mọi trang /Admin/*.aspx
            CurrentAdmin = AuthHelper.RequireAdminOrRedirect(Context);
            if (CurrentAdmin == null) return;

            ActivePage = Path.GetFileName(Request.Path ?? string.Empty).ToLowerInvariant();
            litAdminEmail.Text = Server.HtmlEncode(CurrentAdmin.Email);
            litAdminRole.Text = Server.HtmlEncode(CurrentAdmin.Role);

            using (var db = new SageTechDbContext())
            {
                PendingOrderBadge = db.Orders.Count(o => o.OrderStatus == "Chờ xác nhận" || o.OrderStatus == "Đang giao");
            }
        }
    }
}
