using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX.Admin
{
    public partial class AdminMaster : MasterPage
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
        private string _antiXsrfTokenValue;

        public Users CurrentAdmin { get; private set; }
        public string ActivePage { get; private set; } = string.Empty;
        public int PendingOrderBadge { get; private set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            // Chặn Guest & User thường truy cập mọi trang /Admin/*.aspx
            CurrentAdmin = AuthHelper.RequireAdminOrRedirect(Context);
            if (CurrentAdmin == null) return;

            InitAntiXsrfToken();

            ActivePage = Path.GetFileName(Request.Path ?? string.Empty).ToLowerInvariant();
            litAdminEmail.Text = Server.HtmlEncode(CurrentAdmin.Email);
            litAdminRole.Text = Server.HtmlEncode(CurrentAdmin.Role);
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (CurrentAdmin == null) return;

            using (var db = new SageTechDbContext())
            {
                PendingOrderBadge = db.Orders.Count(o =>
                    o.OrderStatus == "Chờ xác nhận" ||
                    o.OrderStatus == "Pending" ||
                    o.OrderStatus == "Đang giao");
            }
        }

        private void InitAntiXsrfToken()
        {
            var requestCookie = Request.Cookies[AntiXsrfTokenKey];
            Guid requestCookieGuidValue;
            if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
            {
                _antiXsrfTokenValue = requestCookie.Value;
                Page.ViewStateUserKey = _antiXsrfTokenValue;
            }
            else
            {
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N");
                Page.ViewStateUserKey = _antiXsrfTokenValue;

                var responseCookie = new HttpCookie(AntiXsrfTokenKey)
                {
                    HttpOnly = true,
                    Value = _antiXsrfTokenValue,
                    SameSite = SameSiteMode.Lax
                };
                if (Request.IsSecureConnection)
                {
                    responseCookie.Secure = true;
                }
                Response.Cookies.Set(responseCookie);
            }

            Page.PreLoad += master_Page_PreLoad;
        }

        private void master_Page_PreLoad(object sender, EventArgs e)
        {
            string currentUserName = Context.User != null && Context.User.Identity != null && Context.User.Identity.IsAuthenticated
                ? (Context.User.Identity.Name ?? string.Empty)
                : string.Empty;

            if (!IsPostBack)
            {
                ViewState[AntiXsrfTokenKey] = _antiXsrfTokenValue;
                ViewState[AntiXsrfUserNameKey] = currentUserName;
            }
            else
            {
                if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
                    || (string)ViewState[AntiXsrfUserNameKey] != currentUserName)
                {
                    throw new InvalidOperationException("Xác thực Anti-XSRF token thất bại. Vui lòng tải lại trang và thử lại.");
                }
            }
        }
    }
}