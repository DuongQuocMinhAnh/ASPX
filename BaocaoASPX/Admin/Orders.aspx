<%@ Page Title="Quản lý đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="BaocaoASPX.Admin.OrdersPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Lịch sử &amp; Duyệt đơn hàng</h1>
            <p>Tìm theo Tên khách, Mã đơn, Sản phẩm và sắp xếp Mới nhất / Cũ nhất.</p>
        </div>
        <span class="badge b-brown"><asp:Literal ID="litCount" runat="server" Text="0 đơn" /></span>
    </div>

    <asp:Literal ID="litAlert" runat="server" />

    <div class="filter-toolbar">
        <div class="search-compound">
            <asp:DropDownList ID="ddlField" runat="server">
                <asp:ListItem Value="ALL" Text="Tìm theo: Tất cả" />
                <asp:ListItem Value="NAME" Text="Tên khách hàng" />
                <asp:ListItem Value="CODE" Text="Mã đơn hàng" />
                <asp:ListItem Value="PRODUCT" Text="Tên sản phẩm / SKU" />
            </asp:DropDownList>
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Nhập từ khóa tìm kiếm..." />
        </div>
        <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
            <asp:ListItem Value="newest" Text="Thời gian: Mới nhất trước" />
            <asp:ListItem Value="oldest" Text="Thời gian: Cũ nhất trước" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
            <asp:ListItem Value="ALL" Text="Trạng thái: Tất cả" />
            <asp:ListItem Value="Chờ xác nhận" Text="Chờ xác nhận" />
            <asp:ListItem Value="Đang giao" Text="Đang giao" />
            <asp:ListItem Value="Hoàn tất" Text="Hoàn tất" />
            <asp:ListItem Value="Đã hủy" Text="Đã hủy" />
        </asp:DropDownList>
        <asp:Button ID="btnSearch" runat="server" Text="Lọc" CssClass="btn btn-primary btn-sm" OnClick="Filter_Changed" CausesValidation="false" />
    </div>

    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>Mã đơn &amp; Thời gian</th><th>Khách hàng</th><th>Sản phẩm (SKU)</th>
                    <th>Tổng tiền</th><th>PTTT</th><th>Trạng thái</th><th>HĐ VAT</th><th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><span class="code-tag"><%#: Eval("OrderCode") %></span><br /><small style="color:var(--muted);"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></small></td>
                            <td><strong><%#: Eval("CustomerName") %></strong><br /><small><%#: Eval("Phone") %><%# string.IsNullOrEmpty(Convert.ToString(Eval("TaxCode"))) ? "" : " · MST: " + Server.HtmlEncode(Convert.ToString(Eval("TaxCode"))) %></small></td>
                            <td><%#: Eval("ItemsText") %></td>
                            <td><strong style="color:var(--c-brown-dark);"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("GrandTotal"))) %></strong></td>
                            <td><%#: Eval("PaymentMethod") %></td>
                            <td><span class='<%# "badge " + (Convert.ToString(Eval("OrderStatus")) == "Hoàn tất" ? "b-ok" : (Convert.ToString(Eval("OrderStatus")) == "Đã hủy" ? "b-danger" : "b-wait")) %>'><%#: Eval("OrderStatus") %></span></td>
                            <td><span class="badge b-brown"><%# Convert.ToBoolean(Eval("RequireVatInvoice")) ? (string.IsNullOrEmpty(Convert.ToString(Eval("InvoiceNo"))) ? "Chờ xuất HĐ" : Server.HtmlEncode(Convert.ToString(Eval("InvoiceNo")))) : "Bán lẻ" %></span></td>
                            <td style="white-space:nowrap;">
                                <asp:LinkButton ID="btnShip" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Chờ xác nhận" %>' CssClass="btn btn-primary btn-sm" CommandName="Approve" CommandArgument='<%# Eval("OrderId") %>' Text="Duyệt giao" CausesValidation="false" />
                                <asp:LinkButton ID="btnDone" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Đang giao" || Convert.ToString(Eval("OrderStatus")) == "Chờ xác nhận" %>' CssClass="btn btn-brown btn-sm" CommandName="Complete" CommandArgument='<%# Eval("OrderId") %>' Text="Hoàn tất" CausesValidation="false" />
                                <asp:LinkButton ID="btnCancel" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Chờ xác nhận" || Convert.ToString(Eval("OrderStatus")) == "Đang giao" %>' CssClass="btn btn-danger-outline btn-sm" CommandName="Cancel" CommandArgument='<%# Eval("OrderId") %>' Text="Hủy" OnClientClick="return confirm('Hủy đơn và hoàn tồn kho?');" CausesValidation="false" />
                                <asp:Literal ID="litDone" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Hoàn tất" || Convert.ToString(Eval("OrderStatus")) == "Đã hủy" %>' Text="<span style='color:var(--muted);font-size:0.78rem;'>Đã chốt</span>" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
