<%@ Page Title="Thanh toán" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="BaocaoASPX.CheckoutPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <a class="lot-breadcrumb" href="<%= ResolveUrl("~/Cart.aspx") %>">&larr; Quay lại giỏ hàng</a>
        <div class="ed-eyebrow">SageTech Checkout · COD &amp; VietQR · Hóa đơn điện tử</div>
        <h1 class="lot-title" style="margin-bottom:24px;">Thanh toán</h1>

        <asp:Literal ID="litAlert" runat="server" />

        <div class="ed-split">
            <div>
                <div class="ed-panel">
                    <div class="ed-eyebrow" style="margin-bottom:14px;">1. Thông tin giao nhận</div>
                    <div class="ed-form-grid">
                        <div class="ed-form-group">
                            <label class="ed-label" for="<%= txtName.ClientID %>">Họ tên người nhận *</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="ed-input" MaxLength="120" placeholder="Nguyễn Minh Quân" />
                        </div>
                        <div class="ed-form-group">
                            <label class="ed-label" for="<%= txtPhone.ClientID %>">Số điện thoại (10 số VN) *</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="ed-input" MaxLength="15" placeholder="0908456789" />
                        </div>
                    </div>
                    <div class="ed-form-group" style="margin-bottom:0;">
                        <label class="ed-label" for="<%= txtAddress.ClientID %>">Địa chỉ giao hàng *</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="ed-input" MaxLength="300" placeholder="Số nhà, đường, phường/xã, quận/huyện, tỉnh/thành phố" />
                    </div>
                </div>

                <div class="ed-panel">
                    <div class="ed-eyebrow" style="margin-bottom:14px;">2. Phương thức thanh toán</div>
                    <asp:RadioButtonList ID="rblPayment" runat="server" RepeatLayout="Flow" CssClass="ed-pay-rbl">
                        <asp:ListItem Value="COD" Selected="True" Text=" Thanh toán khi nhận hàng (COD)" />
                        <asp:ListItem Value="VietQR" Text=" Chuyển khoản ngân hàng (VietQR)" />
                    </asp:RadioButtonList>
                    <p style="font-size:0.76rem;color:var(--c-taupe);margin:10px 0 0;">Nếu chọn VietQR, mã QR gắn đúng số tiền &amp; mã đơn sẽ hiển thị ngay sau khi bấm Xác nhận đặt hàng.</p>
                </div>

                <div class="ed-panel">
                    <div class="ed-eyebrow" style="margin-bottom:10px;">3. Hóa đơn điện tử (GTGT)</div>
                    <label style="display:flex;align-items:center;gap:9px;font-size:0.86rem;cursor:pointer;">
                        <asp:CheckBox ID="chkVatInv" runat="server" />
                        <span>Yêu cầu xuất hóa đơn GTGT công ty</span>
                    </label>
                    <div id="vatInvBox" class="ed-vat-box" style="margin-top:12px;">
                        <div class="ed-form-grid">
                            <div class="ed-form-group">
                                <label class="ed-label">Tên doanh nghiệp *</label>
                                <asp:TextBox ID="txtCompany" runat="server" CssClass="ed-input" MaxLength="200" placeholder="Công ty TNHH..." />
                            </div>
                            <div class="ed-form-group">
                                <label class="ed-label">Mã số thuế (10 hoặc 13 số) *</label>
                                <asp:TextBox ID="txtTaxCode" runat="server" CssClass="ed-input" MaxLength="13" placeholder="0316482910" />
                            </div>
                        </div>
                        <div class="ed-form-group" style="margin-bottom:0;">
                            <label class="ed-label">Email nhận HĐĐT *</label>
                            <asp:TextBox ID="txtInvEmail" runat="server" CssClass="ed-input" MaxLength="150" placeholder="ketoan@congty.vn" />
                        </div>
                    </div>
                </div>
            </div>

            <aside class="ed-summary-box">
                <div class="ed-eyebrow" style="margin-bottom:14px;">Đơn hàng của bạn</div>
                <asp:Repeater ID="rptItems" runat="server">
                    <ItemTemplate>
                        <div class="ed-sum-row" style="font-size:0.82rem;">
                            <span><%#: Eval("ProductName") %> × <%# Eval("Quantity") %></span>
                            <strong><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("LineTotalInclVat"))) %></strong>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <hr style="border:none;border-top:1px solid var(--c-hairline);margin:12px 0;" />
                <div class="ed-sum-row"><span>Tổng trước VAT</span><strong><asp:Literal ID="litBeforeVat" runat="server" /></strong></div>
                <div class="ed-sum-row"><span>Thuế GTGT (đã gồm)</span><strong><asp:Literal ID="litTotalVat" runat="server" /></strong></div>
                <div class="ed-sum-row total"><span>Tổng thanh toán</span><strong><asp:Literal ID="litGrandTotal" runat="server" /></strong></div>
                <asp:Button ID="btnPlaceOrder" runat="server" Text="Xác nhận đặt hàng →" CssClass="ed-btn-espresso" Style="width:100%;margin-top:16px;cursor:pointer;" OnClick="btnPlaceOrder_Click" />
            </aside>
        </div>
    </section>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
<script>
(function () {
    const chk = document.getElementById("<%= chkVatInv.ClientID %>");
    const box = document.getElementById("vatInvBox");
    function sync() { if (box && chk) box.style.display = chk.checked ? "block" : "none"; }
    if (chk) { chk.addEventListener("change", sync); sync(); }
})();
</script>
</asp:Content>
