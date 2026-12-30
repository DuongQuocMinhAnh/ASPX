using System;
using System.Web.UI;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX.Admin
{
    public partial class DashboardPage : Page
    {
        public string Period { get; private set; } = "month";

        protected void Page_Load(object sender, EventArgs e)
        {
            Period = (Request.QueryString["period"] ?? "month").Trim().ToLowerInvariant();
            if (Period != "quarter" && Period != "year") Period = "month";

            using (var svc = new AdminService())
            {
                var vm = svc.BuildDashboard(Period);
                litPeriodDesc.Text = Server.HtmlEncode(vm.PeriodDescription);
                litChartUnit.Text = Server.HtmlEncode(vm.ChartUnitLabel);

                litGross.Text = AuthHelper.FormatVnd(vm.GrossTotal);
                litGrossSub.Text = string.Format("{0} đơn Hoàn tất hợp lệ", vm.CompletedOrderCount);
                litNet.Text = AuthHelper.FormatVnd(vm.NetRevenue);
                litVat.Text = AuthHelper.FormatVnd(vm.TotalVat);
                litVatSub.Text = string.Format("10%: {0} · 8%: {1}", AuthHelper.FormatVnd(vm.Vat10Amount), AuthHelper.FormatVnd(vm.Vat8Amount));
                litProfit.Text = AuthHelper.FormatVnd(vm.GrossProfit);
                litProfitSub.Text = string.Format("COGS: {0} (Biên {1:0.0}%)", AuthHelper.FormatVnd(vm.TotalCogs), vm.GrossMarginPercent);

                litVat10Pct.Text = vm.Vat10Percent + "%";
                barVat10.Style["width"] = vm.Vat10Percent + "%";
                litVat8Pct.Text = vm.Vat8Percent + "%";
                barVat8.Style["width"] = vm.Vat8Percent + "%";
                litInvPct.Text = string.Format("{0}% ({1}/{2})", vm.InvoiceIssuedPercent, vm.InvoiceIssuedCount, vm.InvoiceRequiredCount);
                barInv.Style["width"] = vm.InvoiceIssuedPercent + "%";

                litInvVal.Text = AuthHelper.FormatVnd(vm.InventoryValue);
                litCodPending.Text = AuthHelper.FormatVnd(vm.CodPendingAmount);

                rptChart.DataSource = vm.ChartPoints;
                rptChart.DataBind();

                rptLedger.DataSource = vm.LedgerRows;
                rptLedger.DataBind();
                phEmptyLedger.Visible = vm.LedgerRows == null || vm.LedgerRows.Count == 0;
            }
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (var svc = new AdminService())
            {
                byte[] bytes = svc.ExportDashboardCsv(Period);
                string fileName = string.Format("BaoCao_DoanhThu_SageTech_{0}_{1}.csv", Period, DateTime.Now.ToString("yyyyMMdd_HHmm"));
                Response.Clear();
                Response.ContentType = "text/csv; charset=utf-8";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.BinaryWrite(bytes);
                Response.End();
            }
        }
    }
}
