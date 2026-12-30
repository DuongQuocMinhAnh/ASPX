<%@ Page Title="Lịch sử đơn hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderHistory.aspx.cs" Inherits="BaocaoASPX.OrderHistoryPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <a class="lot-breadcrumb" href="<%= ResolveUrl("~/Default.aspx") %>">&larr; Quay lại bộ sưu tập</a>
        <div class="ed-eyebrow">SageTech Member · Theo dõi đơn hàng</div>
        <h1 class="lot-title" style="margin-bottom:24px;">Đơn hàng của tôi</h1>

        <asp:Literal ID="litAlert" runat="server" />

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="ed-empty-box">
            <div class="ed-eyebrow" style="margin-bottom:8px;">Chưa có đơn hàng</div>
            <p style="color:#5C4D46;max-width:380px;margin:0 auto 22px;">Bạn chưa đặt đơn hàng nào. Hãy chọn thiết bị yêu thích và đặt hàng ngay hôm nay.</p>
            <a class="ed-btn-espresso" href="<%= ResolveUrl("~/Products.aspx") %>">Khám phá sản phẩm &rarr;</a>
        </asp:Panel>

        <asp:Panel ID="pnlTable" runat="server" Visible="false" Style="overflow-x:auto;">
            <table class="ed-table">
                <thead>
                    <tr>
                        <th>Mã đơn</th><th>Thời gian</th><th>Sản phẩm</th><th>Thanh toán</th>
                        <th style="text-align:right;">Tổng cộng</th><th>Trạng thái</th><th style="text-align:right;">Thao tác</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><a href='<%# ResolveUrl("~/OrderSuccess.aspx?orderCode=" + Server.UrlEncode(Convert.ToString(Eval("OrderCode")))) %>' style="font-weight:600;"><%#: Eval("OrderCode") %></a></td>
                                <td><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></td>
                                <td><%#: Eval("ItemsText") %></td>
                                <td><span class='<%# "ed-pay-badge " + (Convert.ToString(Eval("PaymentMethod")) == "VietQR" ? "qr" : "") %>'><%#: Eval("PaymentMethod") %></span></td>
                                <td style="text-align:right;"><strong><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("GrandTotal"))) %></strong></td>
                                <td><%#: Eval("OrderStatus") %></td>
                                <td style="text-align:right;white-space:nowrap;">
                                    <asp:LinkButton ID="btnCancel" runat="server" Visible='<%# Convert.ToBoolean(Eval("CanCancel")) %>' CssClass="ed-link-danger" CommandName="CancelOrder" CommandArgument='<%# Eval("OrderId") %>' Text="Hủy đơn" OnClientClick="return confirm('Bạn chắc chắn muốn hủy đơn hàng này?');" CausesValidation="false" />
                                    <asp:HyperLink ID="lnkDetail" runat="server" Visible='<%# !Convert.ToBoolean(Eval("CanCancel")) %>' NavigateUrl='<%# "~/OrderSuccess.aspx?orderCode=" + Server.UrlEncode(Convert.ToString(Eval("OrderCode"))) %>' Text="Chi tiết" Style="font-size:0.74rem;text-transform:uppercase;letter-spacing:0.08em;" />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </asp:Panel>
    </section>
</asp:Content>
