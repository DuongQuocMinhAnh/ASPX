<%@ Page Title="Đặt hàng thành công" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderSuccess.aspx.cs" Inherits="BaocaoASPX.OrderSuccessPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <div class="ed-panel" style="max-width:760px;margin:0 auto;">
            <div class="ed-eyebrow" style="color:var(--c-sage-dark);">Đặt hàng thành công</div>
            <h1 class="lot-title" style="margin-bottom:8px;">Mã đơn: <asp:Literal ID="litOrderCode" runat="server" /></h1>
            <p style="color:#5C4D46;margin-top:0;">Cảm ơn bạn đã mua sắm tại SageTech. Đơn hàng đã được ghi nhận và trừ tồn kho tự động.</p>

            <asp:Panel ID="pnlVietQr" runat="server" Visible="false" CssClass="ed-vietqr-card" Style="margin:18px 0;">
                <div class="ed-vietqr-frame"><asp:Image ID="imgVietQr" runat="server" AlternateText="Mã VietQR thanh toán" /></div>
                <div>
                    <div class="ed-eyebrow">Chuyển khoản VietQR (MB Bank)</div>
                    <div class="ed-bank-row"><span>Số tài khoản</span><strong>0901000001</strong></div>
                    <div class="ed-bank-row"><span>Chủ tài khoản</span><strong>CONG TY SAGETECH</strong></div>
                    <div class="ed-bank-row"><span>Số tiền</span><strong><asp:Literal ID="litQrAmount" runat="server" /></strong></div>
                    <div class="ed-bank-row"><span>Nội dung CK</span><strong><asp:Literal ID="litQrMemo" runat="server" /></strong></div>
                </div>
            </asp:Panel>

            <table class="ed-table" style="margin:18px 0;">
                <thead><tr><th>Sản phẩm</th><th>SL</th><th style="text-align:right;">Đơn giá (Gồm VAT)</th><th style="text-align:right;">Thành tiền</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptDetails" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("ProductNameSnapshot") %><br /><small style="color:var(--c-taupe);">SKU: <%#: Eval("SkuSnapshot") %></small></td>
                                <td><%# Eval("Quantity") %></td>
                                <td style="text-align:right;"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("UnitPriceInclVatAtSale"))) %></td>
                                <td style="text-align:right;"><strong><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("UnitPriceInclVatAtSale")) * Convert.ToInt32(Eval("Quantity"))) %></strong></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <div class="ed-sum-row"><span>Tổng trước VAT</span><strong><asp:Literal ID="litBeforeVat" runat="server" /></strong></div>
            <div class="ed-sum-row"><span>Thuế GTGT</span><strong><asp:Literal ID="litVat" runat="server" /></strong></div>
            <div class="ed-sum-row total"><span>Tổng thanh toán</span><strong><asp:Literal ID="litGrandTotal" runat="server" /></strong></div>

            <div style="display:flex;gap:12px;margin-top:22px;flex-wrap:wrap;">
                <a class="ed-btn-espresso" href="<%= ResolveUrl("~/OrderHistory.aspx") %>">Xem lịch sử đơn hàng</a>
                <a class="ed-btn-outline-dark" href="<%= ResolveUrl("~/Default.aspx") %>">Tiếp tục mua sắm</a>
            </div>
        </div>
    </section>
</asp:Content>
