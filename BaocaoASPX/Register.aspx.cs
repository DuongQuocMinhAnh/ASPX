using System;
using System.Web.UI;
using BaocaoASPX.Controllers;

namespace BaocaoASPX
{
    public partial class RegisterPage : Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            using (var svc = new AccountService())
            {
                var res = svc.Register(txtFullName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text, txtConfirm.Text);
                if (!res.Success)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-error'>" + Server.HtmlEncode(res.Message) + "</div>";
                    return;
                }

                Session["FlashSuccess"] = res.Message;
                Response.Redirect("~/Login.aspx", true);
            }
        }
    }
}
