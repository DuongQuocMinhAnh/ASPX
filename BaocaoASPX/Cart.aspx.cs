using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX
{
    public partial class CartPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCart();
            }
        }

        private void BindCart(string flashMessage = null, bool isError = false)
        {
            using (var svc = new CartService())
            {
                var summary = svc.SyncAndSummarize(Session);
                if (!string.IsNullOrEmpty(flashMessage))
                {
                    litAlert.Text = string.Format("<div class='ed-alert {0}'>{1}</div>", isError ? "ed-alert-error" : "ed-alert-success", Server.HtmlEncode(flashMessage));
                }
                else if (summary.Warnings.Count > 0)
                {
                    litAlert.Text = "<div class='ed-alert ed-alert-error'>" + Server.HtmlEncode(string.Join(" ", summary.Warnings)) + "</div>";
                }
                else
                {
                    litAlert.Text = string.Empty;
                }

                pnlEmpty.Visible = summary.Items.Count == 0;
                lblTotalQtyBadge.Visible = summary.Items.Count > 0;
                lblTotalQtyBadge.Text = string.Format("Đang chọn {0} sản phẩm", summary.TotalQuantity);

                rptCart.DataSource = summary.Items;
                rptCart.DataBind();

                litBeforeVat.Text = AuthHelper.FormatVnd(summary.TotalBeforeVat);
                litTotalVat.Text = AuthHelper.FormatVnd(summary.TotalVat);
                litVatSplit.Text = AuthHelper.FormatVnd(summary.Vat10) + " / " + AuthHelper.FormatVnd(summary.Vat8);
                litGrandTotal.Text = AuthHelper.FormatVnd(summary.TotalInclVat);
            }
        }

        protected void rptCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            using (var svc = new CartService())
            {
                ServiceResult res = null;
                if (e.CommandName == "Remove")
                {
                    int variantId;
                    if (int.TryParse(Convert.ToString(e.CommandArgument), out variantId))
                    {
                        res = svc.Remove(Session, variantId);
                    }
                }
                else if (e.CommandName == "Inc" || e.CommandName == "Dec")
                {
                    var parts = Convert.ToString(e.CommandArgument).Split('|');
                    int variantId, qty;
                    if (parts.Length == 2 && int.TryParse(parts[0], out variantId) && int.TryParse(parts[1], out qty))
                    {
                        int nextQty = e.CommandName == "Inc" ? qty + 1 : qty - 1;
                        res = svc.UpdateQuantity(Session, variantId, nextQty);
                    }
                }

                BindCart(res != null ? res.Message : null, res != null && !res.Success);
            }
        }
    }
}
