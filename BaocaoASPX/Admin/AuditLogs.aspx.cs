using System;
using System.Linq;
using System.Web.UI;
using BaocaoASPX.Controllers;

namespace BaocaoASPX.Admin
{
    public partial class AuditLogsPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAuditLogs();
                BindInventory();
            }
        }

        protected void FilterAudit_Changed(object sender, EventArgs e)
        {
            BindAuditLogs();
        }

        protected void FilterInv_Changed(object sender, EventArgs e)
        {
            BindInventory();
        }

        private void BindAuditLogs()
        {
            using (var svc = new AdminService())
            {
                rptAudit.DataSource = svc.GetAuditLogs(200, ddlAuditModule.SelectedValue, txtAuditSearch.Text).Select(a => new
                {
                    a.CreatedAt,
                    AdminName = a.Users != null ? a.Users.FullName : "—",
                    a.Module,
                    a.Action,
                    a.Detail
                }).ToList();
                rptAudit.DataBind();
            }
        }

        private void BindInventory()
        {
            using (var svc = new AdminService())
            {
                rptInv.DataSource = svc.GetInventoryTransactions(200, ddlInvType.SelectedValue, txtInvSearch.Text).Select(i => new
                {
                    i.CreatedAt,
                    SKU = i.ProductVariants != null ? i.ProductVariants.SKU : "—",
                    i.Type,
                    i.Quantity,
                    i.UnitCost,
                    i.ReferenceCode,
                    ActorName = i.Users != null ? i.Users.FullName : "—"
                }).ToList();
                rptInv.DataBind();
            }
        }
    }
}
