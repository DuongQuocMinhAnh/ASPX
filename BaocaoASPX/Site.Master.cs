using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX
{
    public partial class SiteMaster : MasterPage
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
        private string _antiXsrfTokenValue;

        public bool HeroHeader { get; set; }

        public int CartCount
        {
            get
            {
                if (Session != null && Session["CartCount"] != null)
                {
                    int c;
                    if (int.TryParse(Session["CartCount"].ToString(), out c)) return c;
                }
                return 0;
            }
        }

        protected void Page_Init(object sender, EventArgs e)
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

        protected void Page_Load(object sender, EventArgs e)
        {
            using (var cat = new CatalogService())
            {
                rptNavCategories.DataSource = cat.GetActiveCategories();
                rptNavCategories.DataBind();
            }

            if (Request.IsAuthenticated)
            {
                var currentUser = AuthHelper.GetCurrentUser(Context, true);
                if (currentUser != null)
                {
                    phLoggedIn.Visible = true;
                    phLoggedOut.Visible = false;
                    litUserName.Text = Server.HtmlEncode(currentUser.FullName);
                }
                else
                {
                    FormsAuthentication.SignOut();
                    AuthHelper.ClearUserSession(Context);
                    phLoggedIn.Visible = false;
                    phLoggedOut.Visible = true;
                }
            }
            else
            {
                AuthHelper.ClearUserSession(Context);
                phLoggedIn.Visible = false;
                phLoggedOut.Visible = true;
            }

            if (!IsPostBack && Request.QueryString["keyword"] != null)
            {
                txtGlobalSearch.Text = Request.QueryString["keyword"];
            }
        }

        protected void btnGlobalSearch_Click(object sender, EventArgs e)
        {
            string kw = (txtGlobalSearch.Text ?? string.Empty).Trim();
            Response.Redirect("~/Products.aspx" + (string.IsNullOrEmpty(kw) ? string.Empty : "?keyword=" + HttpUtility.UrlEncode(kw)));
        }
    }
}