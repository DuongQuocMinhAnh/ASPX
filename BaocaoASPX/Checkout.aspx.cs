using System;
using System.Web;
using System.Web.UI;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX
{
    public partial class CheckoutPage : Page
    {
        private Users _currentUser;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Auth Gate (UAT-01): Guest bắt buộc đăng nhập, giữ nguyên Session["Cart"]
            _currentUser = AuthHelper.RequireUserOrRedirect(Context);
            if (_currentUser == null) return;

            using (var cartSvc = new CartService())
            {
                var summary = cartSvc.SyncAndSummarize(Session);
                if (summary.Items.Count == 0)
                {
                    Response.Redirect("~/Cart.aspx", true);
                    return;
                }

                rptItems.DataSource = summary.Items;
                rptItems.DataBind();
                litBeforeVat.Text = AuthHelper.FormatVnd(summary.TotalBeforeVat);
                litTotalVat.Text = AuthHelper.FormatVnd(summary.TotalVat);
                litGrandTotal.Text = AuthHelper.FormatVnd(summary.TotalInclVat);
            }

            if (!IsPostBack)
            {
                txtName.Text = _currentUser.FullName;
                txtPhone.Text = _currentUser.Phone;
                txtInvEmail.Text = _currentUser.Email;
            }
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            using (var svc = new CheckoutService())
            {
                var res = svc.PlaceOrder(
                    Session,
                    _currentUser,
                    txtName.Text,
                    txtPhone.Text,
                    txtAddress.Text,
                    rblPayment.SelectedValue,
                    chkVatInv.Checked,
                    txtCompany.Text,
                    txtTaxCode.Text,
                    txtInvEmail.Text);

                if (!res.Success)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-error'>" + Server.HtmlEncode(res.Message) + "</div>";
                    return;
                }

                Response.Redirect("~/OrderSuccess.aspx?orderCode=" + HttpUtility.UrlEncode(res.Data), true);
            }
        }
    }
}
