using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;

namespace BaocaoASPX
{
    public partial class OrderHistoryPage : Page
    {
        private Users _user;

        protected void Page_Load(object sender, EventArgs e)
        {
            _user = AuthHelper.RequireUserOrRedirect(Context);
            if (_user == null) return;

            if (!IsPostBack) BindOrders();
        }

        private void BindOrders(string msg = null, bool isError = false)
        {
            if (!string.IsNullOrEmpty(msg))
            {
                litAlert.Text = string.Format("<div class='ed-alert {0}'>{1}</div>", isError ? "ed-alert-error" : "ed-alert-success", Server.HtmlEncode(msg));
            }

            using (var svc = new AccountService())
            {
                var orders = svc.GetUserOrders(_user.UserId);
                pnlEmpty.Visible = orders.Count == 0;
                pnlTable.Visible = orders.Count > 0;
                rptOrders.DataSource = orders.Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedAt,
                    o.PaymentMethod,
                    o.GrandTotal,
                    o.OrderStatus,
                    CanCancel = o.OrderStatus == "Chờ xác nhận" || o.OrderStatus == "Pending",
                    ItemsText = string.Join(", ", o.OrderDetails.Select(d => d.ProductNameSnapshot + " × " + d.Quantity))
                }).ToList();
                rptOrders.DataBind();
            }
        }

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "CancelOrder")
            {
                int orderId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out orderId))
                {
                    using (var svc = new AccountService())
                    {
                        var res = svc.CancelOrderByUser(orderId, _user.UserId);
                        BindOrders(res.Message, !res.Success);
                    }
                }
            }
        }
    }
}
