<%@ Page Title="Nhật ký hệ thống & Kho" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AuditLogs.aspx.cs" Inherits="BaocaoASPX.Admin.AuditLogsPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Kho &amp; Nhật ký Audit Log</h1>
            <p>Truy vết toàn bộ hoạt động nhập sản phẩm, duyệt/hủy đơn, tài khoản và biến động tồn kho.</p>
        </div>
    </div>

    <div class="section-head-row">
        <h3>1. Nhật ký thao tác quản trị (Audit Log)</h3>
        <span class="badge b-brown"><%: rptAudit.Items.Count %> bản ghi</span>
    </div>
    <div class="filter-toolbar">
        <asp:DropDownList ID="ddlAuditModule" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterAudit_Changed">
            <asp:ListItem Value="ALL" Text="Phân hệ: Tất cả" />
            <asp:ListItem Value="Orders" Text="Orders (Đơn hàng)" />
            <asp:ListItem Value="Products" Text="Products (Sản phẩm)" />
            <asp:ListItem Value="ProductVariants" Text="ProductVariants (Biến thể SKU)" />
            <asp:ListItem Value="Users" Text="Users (Tài khoản)" />
            <asp:ListItem Value="Inventory" Text="Inventory (Kho)" />
        </asp:DropDownList>
        <asp:TextBox ID="txtAuditSearch" runat="server" placeholder="Tìm hành động, chi tiết, người thực hiện..." Style="flex:1;min-width:220px;" />
        <asp:Button ID="btnFilterAudit" runat="server" Text="Lọc" CssClass="btn btn-primary btn-sm" OnClick="FilterAudit_Changed" CausesValidation="false" />
    </div>
    <div class="table-wrap" style="margin-bottom:24px;">
        <table>
            <thead>
                <tr><th>Thời gian</th><th>Người thực hiện</th><th>Phân hệ</th><th>Hành động</th><th>Chi tiết</th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptAudit" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td style="white-space:nowrap;"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></td>
                            <td><strong><%#: Eval("AdminName") %></strong></td>
                            <td><span class="badge b-brown"><%#: Eval("Module") %></span></td>
                            <td><span class="code-tag"><%#: Eval("Action") %></span></td>
                            <td class="cell-wrap-detail"><%#: Eval("Detail") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <% if (rptAudit.Items.Count == 0) { %>
                <tr><td colspan="5" class="empty-state">Chưa có nhật ký thao tác quản trị nào.</td></tr>
                <% } %>
            </tbody>
        </table>
    </div>

    <div class="section-head-row">
        <h3>2. Sổ kho (Inventory Transactions)</h3>
        <span class="badge b-wait"><%: rptInv.Items.Count %> giao dịch</span>
    </div>
    <div class="filter-toolbar">
        <asp:DropDownList ID="ddlInvType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterInv_Changed">
            <asp:ListItem Value="ALL" Text="Loại giao dịch: Tất cả" />
            <asp:ListItem Value="IMPORT" Text="IMPORT (Nhập kho)" />
            <asp:ListItem Value="EXPORT" Text="EXPORT (Xuất bán)" />
            <asp:ListItem Value="RETURN" Text="RETURN (Hoàn kho)" />
            <asp:ListItem Value="ADJUST_OUT" Text="ADJUST_OUT (Điều chỉnh giảm)" />
        </asp:DropDownList>
        <asp:TextBox ID="txtInvSearch" runat="server" placeholder="Tìm mã SKU, mã tham chiếu, người thực hiện..." Style="flex:1;min-width:220px;" />
        <asp:Button ID="btnFilterInv" runat="server" Text="Lọc" CssClass="btn btn-primary btn-sm" OnClick="FilterInv_Changed" CausesValidation="false" />
    </div>
    <div class="table-wrap">
        <table>
            <thead>
                <tr><th>Thời gian</th><th>Mã SKU</th><th>Loại giao dịch</th><th>Số lượng</th><th>Đơn giá vốn</th><th>Tham chiếu</th><th>Thực hiện</th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptInv" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td style="white-space:nowrap;"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></td>
                            <td><span class="code-tag"><%#: Eval("SKU") %></span></td>
                            <td><span class='<%# "badge " + (Convert.ToString(Eval("Type")) == "IMPORT" || Convert.ToString(Eval("Type")) == "RETURN" ? "b-ok" : "b-wait") %>'><%#: Eval("Type") %></span></td>
                            <td><strong><%# Eval("Quantity") %></strong></td>
                            <td><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("UnitCost"))) %></td>
                            <td><%#: Eval("ReferenceCode") %></td>
                            <td><%#: Eval("ActorName") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <% if (rptInv.Items.Count == 0) { %>
                <tr><td colspan="7" class="empty-state">Chưa có giao dịch nhập/xuất/hoàn kho nào.</td></tr>
                <% } %>
            </tbody>
        </table>
    </div>
</asp:Content>
