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
                using (var svc = new AdminService())
                {
                    rptAudit.DataSource = svc.GetAuditLogs().Select(a => new
                    {
                        a.CreatedAt,
                        AdminName = a.Users != null ? a.Users.FullName : "—",
                        a.Module,
                        a.Action,
                        a.Detail
                    }).ToList();
                    rptAudit.DataBind();

                    rptInv.DataSource = svc.GetInventoryTransactions().Select(i => new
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
}
