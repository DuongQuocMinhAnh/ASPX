<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="BaocaoASPX.CartPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <a class="lot-breadcrumb" href="<%= ResolveUrl("~/Default.aspx") %>">&larr; Quay lại bộ sưu tập</a>
        <div class="ed-cart-header">
            <div>
                <div class="ed-eyebrow">SageTech Cart · Giá niêm yết đã gồm VAT</div>
                <h1 class="lot-title" style="margin:0;">Giỏ hàng</h1>
            </div>
            <asp:Label ID="lblTotalQtyBadge" runat="server" CssClass="ed-cart-stock" Visible="false" />
        </div>

        <asp:Literal ID="litAlert" runat="server" />

        <div class="ed-split">
            <div>
                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="ed-empty-box">
                    <div class="ed-eyebrow" style="margin-bottom:8px;">Giỏ hàng trống</div>
                    <p style="color:#5C4D46;max-width:400px;margin:0 auto 22px;">Bạn chưa có sản phẩm nào trong giỏ. Hãy khám phá thiết bị chính hãng tại SageTech.</p>
                    <a class="ed-btn-espresso" href="<%= ResolveUrl("~/Products.aspx") %>">Khám phá sản phẩm &rarr;</a>
                </asp:Panel>

                <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
                    <ItemTemplate>
                        <div class="ed-cart-row">
                            <a class="ed-cart-thumb" style="background:radial-gradient(circle at 50% 40%, #7C5F46 0%, #443224 100%);" href='<%# ResolveUrl("~/ProductDetail.aspx?id=" + Eval("ProductId") + "&variantId=" + Eval("VariantId")) %>'>
                                <span style="color:#F1DEC9;font-family:var(--font-serif);font-style:italic;font-size:0.95rem;letter-spacing:0.12em;">ST</span>
                            </a>
                            <div>
                                <div class="ed-eyebrow">SKU: <%#: Eval("SKU") %></div>
                                <div class="ed-cart-title">
                                    <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=" + Eval("ProductId") + "&variantId=" + Eval("VariantId")) %>' style="text-decoration:none;"><%#: Eval("ProductName") %></a>
                                </div>
                                <div class="ed-cart-sub"><%#: Eval("Capacity") %> · <%#: Eval("ColorName") %> · <%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("SalePriceInclVat"))) %> (VAT <%# string.Format("{0:0.##}%", Eval("VatRate")) %>)</div>
                                <span class="ed-cart-stock">Tồn kho: <%# Eval("StockQty") %></span>
                            </div>
                            <div class="ed-cart-actions">
                                <div class="ed-cart-line-total"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("LineTotalInclVat"))) %></div>
                                <div class="ed-qty-stepper">
                                    <asp:LinkButton ID="btnDec" runat="server" CssClass="ed-qty-btn" CommandName="Dec" CommandArgument='<%# Eval("VariantId") + "|" + Eval("Quantity") %>' Text="−" CausesValidation="false" />
                                    <span class="ed-qty-val"><%# Eval("Quantity") %></span>
                                    <asp:LinkButton ID="btnInc" runat="server" CssClass="ed-qty-btn" CommandName="Inc" CommandArgument='<%# Eval("VariantId") + "|" + Eval("Quantity") %>' Text="+" CausesValidation="false" />
                                </div>
                                <asp:LinkButton ID="btnRemove" runat="server" CssClass="ed-link-danger" CommandName="Remove" CommandArgument='<%# Eval("VariantId") %>' Text="Xóa" CausesValidation="false" />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <aside class="ed-summary-box">
                <div class="ed-eyebrow" style="margin-bottom:14px;">Tóm tắt giỏ hàng</div>
                <div class="ed-sum-row"><span>Giá trị trước VAT</span><strong><asp:Literal ID="litBeforeVat" runat="server" /></strong></div>
                <div class="ed-sum-row"><span>Thuế GTGT (đã gồm)</span><strong><asp:Literal ID="litTotalVat" runat="server" /></strong></div>
                <div class="ed-sum-row" style="font-size:0.78rem;color:var(--c-taupe);"><span>Trong đó VAT 10% / 8%</span><span><asp:Literal ID="litVatSplit" runat="server" /></span></div>
                <div class="ed-sum-row"><span>Vận chuyển</span><span>Miễn phí</span></div>
                <div class="ed-sum-row total"><span>Tổng cộng</span><strong><asp:Literal ID="litGrandTotal" runat="server" /></strong></div>
                <a class="ed-btn-espresso" style="width:100%;text-align:center;margin-top:16px;" href="<%= ResolveUrl("~/Checkout.aspx") %>">Tiến hành thanh toán &rarr;</a>
                <p style="font-size:0.72rem;color:var(--c-taupe);margin:10px 0 0;text-align:center;">Khách vãng lai sẽ được chuyển sang Đăng nhập (giỏ hàng giữ nguyên).</p>
            </aside>
        </div>
    </section>
</asp:Content>
