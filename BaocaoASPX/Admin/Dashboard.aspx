<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BaocaoASPX.Admin.DashboardPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Dashboard</h1>
            <p><asp:Literal ID="litPeriodDesc" runat="server" /></p>
        </div>
        <div style="display:flex;gap:6px;flex-wrap:wrap;align-items:center;">
            <a class='<%= "btn btn-sm " + (Period == "month" ? "btn-primary" : "btn-outline") %>' href='<%= "Dashboard.aspx?period=month&year=" + SelectedYear + "&month=" + SelectedMonth %>'>Theo Tháng</a>
            <a class='<%= "btn btn-sm " + (Period == "quarter" ? "btn-primary" : "btn-outline") %>' href='<%= "Dashboard.aspx?period=quarter&year=" + SelectedYear + "&quarter=" + SelectedQuarter %>'>Theo Quý</a>
            <a class='<%= "btn btn-sm " + (Period == "year" ? "btn-primary" : "btn-outline") %>' href='<%= "Dashboard.aspx?period=year&year=" + SelectedYear %>'>Cả năm</a>
            <asp:Button ID="btnExportCsv" runat="server" Text="Xuất Excel (.csv)" CssClass="btn btn-sm btn-brown-dark" OnClick="btnExportCsv_Click" CausesValidation="false" />
        </div>
    </div>

    <div class="filter-toolbar" style="margin-bottom:18px;align-items:center;">
        <span style="font-size:0.82rem;font-weight:700;color:var(--c-dark);">Chọn kỳ báo cáo:</span>
        <asp:DropDownList ID="ddlYear" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PeriodFilter_Changed" aria-label="Chọn năm" />
        <asp:PlaceHolder ID="phMonth" runat="server">
            <asp:DropDownList ID="ddlMonth" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PeriodFilter_Changed" aria-label="Chọn tháng" />
        </asp:PlaceHolder>
        <asp:PlaceHolder ID="phQuarter" runat="server" Visible="false">
            <asp:DropDownList ID="ddlQuarter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PeriodFilter_Changed" aria-label="Chọn quý" />
        </asp:PlaceHolder>
        <a href="Dashboard.aspx" class="btn btn-outline btn-sm" style="margin-left:auto;">Về kỳ mới nhất</a>
    </div>

    <div class="stats-grid">
        <div class="stat-card">
            <div class="lbl">Tổng tiền thu (Gồm VAT)</div>
            <div class="val"><asp:Literal ID="litGross" runat="server" /></div>
            <div class="sub"><asp:Literal ID="litGrossSub" runat="server" /></div>
        </div>
        <div class="stat-card teal">
            <div class="lbl">Doanh thu thuần (Chưa VAT)</div>
            <div class="val"><asp:Literal ID="litNet" runat="server" /></div>
            <div class="sub">Đã bóc tách ngược thuế GTGT</div>
        </div>
        <div class="stat-card brown">
            <div class="lbl">Thuế GTGT đầu ra phải nộp</div>
            <div class="val"><asp:Literal ID="litVat" runat="server" /></div>
            <div class="sub"><asp:Literal ID="litVatSub" runat="server" /></div>
        </div>
        <div class="stat-card dark">
            <div class="lbl">Lợi nhuận gộp (Sau COGS)</div>
            <div class="val"><asp:Literal ID="litProfit" runat="server" /></div>
            <div class="sub"><asp:Literal ID="litProfitSub" runat="server" /></div>
        </div>
    </div>

    <div class="dash-split">
        <div class="card-box" style="margin-bottom:0;">
            <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                <strong style="color:var(--c-dark);font-size:0.9rem;">Doanh thu chưa VAT &amp; Lợi nhuận gộp</strong>
                <span style="font-size:0.75rem;color:var(--muted);"><asp:Literal ID="litChartUnit" runat="server" /></span>
            </div>
            <div class="bar-chart">
                <asp:Repeater ID="rptChart" runat="server">
                    <ItemTemplate>
                        <div class="bar-col" title='<%# "DT: " + BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("NetRevenue"))) + " | Lãi gộp: " + BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("GrossProfit"))) %>'>
                            <div class="bar-pair">
                                <div class="bar rev" style='<%# "height:" + Eval("RevenueHeightPercent") + "%;" %>'></div>
                                <div class="bar prof" style='<%# "height:" + Eval("ProfitHeightPercent") + "%;" %>'></div>
                            </div>
                            <div class="bar-lbl"><%#: Eval("Label") %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div style="display:flex;gap:14px;margin-top:10px;font-size:0.77rem;color:var(--muted);">
                <span><span style="display:inline-block;width:10px;height:10px;background:var(--c-primary);border-radius:2px;margin-right:4px;"></span>Doanh thu thuần</span>
                <span><span style="display:inline-block;width:10px;height:10px;background:var(--c-brown);border-radius:2px;margin-right:4px;"></span>Lợi nhuận gộp</span>
            </div>
        </div>

        <div class="card-box" style="margin-bottom:0;">
            <strong style="color:var(--c-dark);font-size:0.9rem;display:block;margin-bottom:12px;">Cơ cấu Thuế suất &amp; Hóa đơn Điện tử</strong>
            <div style="margin-bottom:12px;">
                <div style="display:flex;justify-content:space-between;font-size:0.82rem;"><span>Nhóm VAT 10%</span><strong><asp:Literal ID="litVat10Pct" runat="server" /></strong></div>
                <div class="progress-track"><div class="progress-fill" id="barVat10" runat="server" style="background:var(--c-brown-dark);"></div></div>
            </div>
            <div style="margin-bottom:12px;">
                <div style="display:flex;justify-content:space-between;font-size:0.82rem;"><span>Nhóm VAT 8%</span><strong><asp:Literal ID="litVat8Pct" runat="server" /></strong></div>
                <div class="progress-track"><div class="progress-fill" id="barVat8" runat="server" style="background:var(--c-primary);"></div></div>
            </div>
            <div style="margin-bottom:12px;">
                <div style="display:flex;justify-content:space-between;font-size:0.82rem;"><span>Tỷ lệ đã xuất HĐĐT</span><strong><asp:Literal ID="litInvPct" runat="server" /></strong></div>
                <div class="progress-track"><div class="progress-fill" id="barInv" runat="server" style="background:var(--c-secondary);"></div></div>
            </div>
            <div style="font-size:0.78rem;color:var(--muted);padding-top:10px;border-top:1px dashed var(--border);">
                Giá trị tồn kho: <strong style="color:var(--c-brown-dark);"><asp:Literal ID="litInvVal" runat="server" /></strong> ·
                COD chờ thu: <strong style="color:var(--c-dark);"><asp:Literal ID="litCodPending" runat="server" /></strong>
            </div>
        </div>
    </div>

    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>Mã đơn / Ngày</th><th>Khách hàng / MST</th><th>Tổng thu (Gồm VAT)</th>
                    <th>DT chưa VAT</th><th>Thuế GTGT</th><th>COGS</th><th>Lãi gộp</th><th>HĐĐT</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptLedger" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><span class="code-tag"><%#: Eval("OrderCode") %></span><br /><small style="color:var(--muted);"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></small></td>
                            <td><strong><%#: Eval("CustomerName") %></strong><br /><small><%#: Eval("TaxCodeDisplay") %></small></td>
                            <td><strong><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("GrandTotal"))) %></strong></td>
                            <td><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("NetRevenue"))) %></td>
                            <td><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("VatAmount"))) %> (<%#: Eval("VatRateLabel") %>)</td>
                            <td><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("Cogs"))) %></td>
                            <td style="color:#2D4025;font-weight:700;"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("GrossProfit"))) %></td>
                            <td><span class='<%# "badge " + (Convert.ToBoolean(Eval("InvoicePending")) ? "b-brown" : "b-ok") %>'><%#: Eval("InvoiceBadgeText") %></span></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:PlaceHolder ID="phEmptyLedger" runat="server" Visible="false">
                    <tr><td colspan="8" style="text-align:center;color:var(--muted);padding:28px 12px;">Chưa có đơn hàng Hoàn tất nào trong kỳ này.</td></tr>
                </asp:PlaceHolder>
            </tbody>
        </table>
    </div>
</asp:Content>