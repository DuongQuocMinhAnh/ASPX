using System;
using System.Web.UI;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX
{
    public partial class LoginPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string returnUrl = Request.QueryString["returnUrl"] ?? Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl) && returnUrl.IndexOf("Checkout", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-info'>Vui lòng đăng nhập để tiếp tục <strong>thanh toán đơn hàng</strong>. Giỏ hàng tạm của bạn vẫn được giữ nguyên.</div>";
                }
                else if (Session != null && Session["FlashSuccess"] != null)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-success'>" + Server.HtmlEncode(Session["FlashSuccess"].ToString()) + "</div>";
                    Session.Remove("FlashSuccess");
                }
                else if (Session != null && Session["FlashError"] != null)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-error'>" + Server.HtmlEncode(Session["FlashError"].ToString()) + "</div>";
                    Session.Remove("FlashError");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            using (var svc = new AccountService())
            {
                var res = svc.Login(Context, txtEmail.Text, txtPassword.Text, chkRemember.Checked);
                if (!res.Success)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-error'>" + Server.HtmlEncode(res.Message) + "</div>";
                    return;
                }

                if (AuthHelper.IsAdminRole(res.Data))
                {
                    Response.Redirect("~/Admin/Dashboard.aspx", true);
                    return;
                }

                string returnUrl = Request.QueryString["returnUrl"] ?? Request.QueryString["ReturnUrl"];
                if (AuthHelper.IsSafeLocalUrl(returnUrl))
                {
                    Response.Redirect(returnUrl, true);
                    return;
                }

                Response.Redirect("~/Default.aspx", true);
            }
        }
    }
}
