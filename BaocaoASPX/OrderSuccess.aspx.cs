using System;
using System.Web;
using System.Web.UI;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX
{
    public partial class OrderSuccessPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = AuthHelper.RequireUserOrRedirect(Context);
            if (user == null) return;

            string code = Request.QueryString["orderCode"];
            using (var svc = new CheckoutService())
            {
                var order = svc.GetOrderByCodeForUser(code, user);
                if (order == null)
                {
                    Response.Redirect("~/Default.aspx", true);
                    return;
                }

                litOrderCode.Text = Server.HtmlEncode(order.OrderCode);
                litBeforeVat.Text = AuthHelper.FormatVnd(order.TotalBeforeVat);
                litVat.Text = AuthHelper.FormatVnd(order.TotalVat);
                litGrandTotal.Text = AuthHelper.FormatVnd(order.GrandTotal);

                rptDetails.DataSource = order.OrderDetails;
                rptDetails.DataBind();

                if (string.Equals(order.PaymentMethod, "VietQR", StringComparison.OrdinalIgnoreCase))
                {
                    pnlVietQr.Visible = true;
                    long amount = (long)Math.Round(order.GrandTotal, 0, MidpointRounding.AwayFromZero);
                    imgVietQr.ImageUrl = string.Format("https://img.vietqr.io/image/MB-0901000001-compact2.png?amount={0}&addInfo={1}&accountName=SAGETECH", amount, HttpUtility.UrlEncode(order.OrderCode));
                    litQrAmount.Text = AuthHelper.FormatVnd(order.GrandTotal);
                    litQrMemo.Text = Server.HtmlEncode(order.OrderCode);
                }
            }
        }
    }
}
