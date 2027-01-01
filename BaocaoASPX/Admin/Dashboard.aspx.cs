using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;
using BaocaoASPX.Controllers.Helpers;

namespace BaocaoASPX.Admin
{
    public partial class DashboardPage : Page
    {
        public string Period { get; private set; } = "month";
        public int SelectedYear { get; private set; }
        public int SelectedMonth { get; private set; }
        public int SelectedQuarter { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Period = (Request.QueryString["period"] ?? "month").Trim().ToLowerInvariant();
            if (Period != "quarter" && Period != "year") Period = "month";

            if (!IsPostBack)
            {
                int? qYear = ParseQueryInt("year");
                int? qMonth = ParseQueryInt("month");
                int? qQuarter = ParseQueryInt("quarter");
                BindDashboard(qYear, qMonth, qQuarter);
            }
            else
            {
                int fallbackYear = ViewState["SelYear"] != null ? (int)ViewState["SelYear"] : DateTime.Now.Year;
                int fallbackMonth = ViewState["SelMonth"] != null ? (int)ViewState["SelMonth"] : DateTime.Now.Month;
                int fallbackQuarter = ViewState["SelQuarter"] != null ? (int)ViewState["SelQuarter"] : (((DateTime.Now.Month - 1) / 3) + 1);

                SelectedYear = ParseControlInt(ddlYear, fallbackYear);
                SelectedMonth = phMonth.Visible ? ParseControlInt(ddlMonth, fallbackMonth) : fallbackMonth;
                SelectedQuarter = phQuarter.Visible ? ParseControlInt(ddlQuarter, fallbackQuarter) : fallbackQuarter;
            }
        }

        private void BindDashboard(int? year, int? month, int? quarter)
        {
            using (var svc = new AdminService())
            {
                var vm = svc.BuildDashboard(Period, year, month, quarter);

                SelectedYear = vm.SelectedYear;
                SelectedMonth = vm.SelectedMonth;
                SelectedQuarter = vm.SelectedQuarter;
                ViewState["SelYear"] = vm.SelectedYear;
                ViewState["SelMonth"] = vm.SelectedMonth;
                ViewState["SelQuarter"] = vm.SelectedQuarter;

                ddlYear.Items.Clear();
                foreach (int y in vm.AvailableYears)
                {
                    ddlYear.Items.Add(new ListItem("Năm " + y, y.ToString()));
                }
                if (ddlYear.Items.FindByValue(vm.SelectedYear.ToString()) != null)
                {
                    ddlYear.SelectedValue = vm.SelectedYear.ToString();
                }

                ddlMonth.Items.Clear();
                for (int m = 1; m <= 12; m++)
                {
                    ddlMonth.Items.Add(new ListItem(string.Format("Tháng {0:00}", m), m.ToString()));
                }
                ddlMonth.SelectedValue = vm.SelectedMonth.ToString();

                ddlQuarter.Items.Clear();
                for (int q = 1; q <= 4; q++)
                {
                    ddlQuarter.Items.Add(new ListItem("Quý " + q, q.ToString()));
                }
                ddlQuarter.SelectedValue = vm.SelectedQuarter.ToString();

                phMonth.Visible = Period == "month";
                phQuarter.Visible = Period == "quarter";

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

        protected void PeriodFilter_Changed(object sender, EventArgs e)
        {
            string url;
            if (Period == "year")
            {
                url = string.Format("~/Admin/Dashboard.aspx?period=year&year={0}", SelectedYear);
            }
            else if (Period == "quarter")
            {
                url = string.Format("~/Admin/Dashboard.aspx?period=quarter&year={0}&quarter={1}", SelectedYear, SelectedQuarter);
            }
            else
            {
                url = string.Format("~/Admin/Dashboard.aspx?period=month&year={0}&month={1}", SelectedYear, SelectedMonth);
            }

            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (var svc = new AdminService())
            {
                byte[] bytes = svc.ExportDashboardCsv(Period, SelectedYear, SelectedMonth, SelectedQuarter);
                string periodTag = Period == "year"
                    ? SelectedYear.ToString()
                    : Period == "quarter"
                        ? string.Format("Q{0}_{1}", SelectedQuarter, SelectedYear)
                        : string.Format("T{0:00}_{1}", SelectedMonth, SelectedYear);

                string fileName = string.Format("BaoCao_DoanhThu_SageTech_{0}_{1}.csv", periodTag, DateTime.Now.ToString("yyyyMMdd_HHmm"));
                Response.Clear();
                Response.ContentType = "text/csv; charset=utf-8";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.BinaryWrite(bytes);
                Response.End();
            }
        }

        private int? ParseQueryInt(string key)
        {
            int val;
            return int.TryParse(Request.QueryString[key], out val) ? (int?)val : null;
        }

        private static int ParseControlInt(ListControl ddl, int fallback)
        {
            int val;
            return ddl != null && int.TryParse(ddl.SelectedValue, out val) ? val : fallback;
        }
    }
}