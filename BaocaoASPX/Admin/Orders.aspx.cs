using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;

namespace BaocaoASPX.Admin
{
    public partial class OrdersPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindOrders();
        }

        private void BindOrders()
        {
            using (var svc = new AdminService())
            {
                var list = svc.GetOrders(ddlField.SelectedValue, txtSearch.Text, ddlSort.SelectedValue, ddlStatus.SelectedValue);
                litCount.Text = string.Format("Hiển thị {0} đơn hàng", list.Count);
                rptOrders.DataSource = list;
                rptOrders.DataBind();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindOrders();
        }

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int orderId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out orderId)) return;

            var master = Master as AdminMaster;
            int adminId = master != null && master.CurrentAdmin != null ? master.CurrentAdmin.UserId : 0;
            if (adminId <= 0)
            {
                litAlert.Text = "<div class='badge b-danger' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>Phiên đăng nhập quản trị không hợp lệ. Vui lòng đăng nhập lại.</div>";
                return;
            }

            var txtInv = e.Item.FindControl("txtInvoiceNo") as TextBox;
            string invoiceNo = txtInv != null ? txtInv.Text : null;

            using (var svc = new AdminService())
            {
                ServiceResult res;
                if (e.CommandName == "IssueInvoice")
                {
                    res = svc.UpdateOrderInvoiceNo(adminId, orderId, invoiceNo);
                }
                else
                {
                    string nextStatus = e.CommandName == "Approve" ? "Đang giao"
                        : e.CommandName == "Complete" ? "Hoàn tất"
                        : e.CommandName == "Cancel" ? "Đã hủy"
                        : null;
                    if (nextStatus == null) return;

                    string completeInv = (e.CommandName == "Complete" && !string.IsNullOrWhiteSpace(invoiceNo))
                        ? invoiceNo
                        : null;
                    res = svc.UpdateOrderStatus(adminId, orderId, nextStatus, completeInv);
                }

                litAlert.Text = string.Format("<div class='badge {0}' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>{1}</div>",
                    res.Success ? "b-ok" : "b-danger", Server.HtmlEncode(res.Message));
                BindOrders();
            }
        }
    }
}