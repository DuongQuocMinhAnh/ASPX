<%@ Page Title="Chi tiết sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="BaocaoASPX.ProductDetailPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="ed-empty-box">
            <div class="ed-eyebrow">Không tìm thấy sản phẩm</div>
            <p style="color:#5C4D46;margin:12px 0 20px;">Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.</p>
            <a class="ed-btn-espresso" href="<%= ResolveUrl("~/Products.aspx") %>">Xem tất cả sản phẩm &rarr;</a>
        </asp:Panel>

        <asp:Panel ID="pnlDetail" runat="server" Visible="true">
            <div class="lot-grid" id="lotContainer">
                <div class="ed-reveal is-visible">
                    <a class="lot-breadcrumb" href="<%= ResolveUrl("~/Default.aspx") %>">&larr; Bộ sưu tập · Lot <%= ProductId.ToString("00") %></a>
                    <h1 class="lot-title"><asp:Literal ID="litName" runat="server" /></h1>
                    <div class="lot-origin"><asp:Literal ID="litOrigin" runat="server" /></div>
                    <p class="lot-story"><asp:Literal ID="litStory" runat="server" /></p>

                    <table class="lot-spec-table">
                        <tbody>
                            <asp:Repeater ID="rptSpecs" runat="server">
                                <ItemTemplate><tr><td><%#: Eval("Key") %></td><td><%#: Eval("Value") %></td></tr></ItemTemplate>
                            </asp:Repeater>
                            <tr><td>Bảo hành</td><td><asp:Literal ID="litWarranty" runat="server" /></td></tr>
                            <tr><td>Mã SKU</td><td id="lotSpecSku"><asp:Literal ID="litSku" runat="server" /></td></tr>
                        </tbody>
                    </table>

                    <div class="lot-selector-block">
                        <div class="ed-eyebrow" style="margin-bottom:8px;">Phiên bản (Dung lượng × Màu sắc)</div>
                        <div class="lot-var-list" id="lotVarList"></div>
                    </div>

                    <div class="lot-action-bar">
                        <div class="lot-action-metrics">
                            <div>
                                <div class="ed-eyebrow">Giá thanh toán (Đã gồm VAT <asp:Literal ID="litVatRate" runat="server" />%)</div>
                                <div class="lot-price-big" id="lotPrice"></div>
                                <div class="lot-vat-breakdown" id="lotVat"></div>
                            </div>
                            <div style="text-align:right;">
                                <div class="ed-eyebrow">Tồn kho</div>
                                <div style="font-weight:600;" id="lotStock"></div>
                            </div>
                        </div>
                        <div style="display:flex;gap:10px;flex-wrap:wrap;">
                            <button type="button" class="ed-btn-espresso" id="btnAdd" style="flex:1;">Thêm vào giỏ &rarr;</button>
                            <button type="button" class="ed-btn-outline-dark" id="btnBuy">Mua ngay</button>
                        </div>
                    </div>
                </div>

                <div class="ed-reveal is-visible">
                    <div class="lot-media-main" id="lotMediaMain">
                        <div class="lot-media-bg" id="lotMediaBg"></div>
                        <span class="ed-lot-tag" id="lotMediaTag"></span>
                        <div class="lot-media-art" id="lotMediaArt"></div>
                        <span class="ed-vat-tag" id="lotMediaSku"></span>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </section>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
<script>
(function () {
    const ui = window.SageTechUI;
    const p = <%= ProductJson %>;
    if (!p || !p.variants || !p.variants.length) return;

    const reqVarId = Number(new URLSearchParams(location.search).get("variantId"));
    let vIdx = Math.max(0, p.variants.findIndex(x => x.variantId === reqVarId));

    const FEATURED_HERO_IMG = '<%= ResolveUrl("~/Content/images/products/hero-tet-iphone.jpg") %>';
    const isFlagship = p && p.name && p.name.toLowerCase().includes("iphone");

    function escHtml(s) {
        return String(s == null ? "" : s).replace(/[&<>"']/g, c => ({
            "&": "&amp;", "<": "&lt;", ">": "&gt;", "\"": "&quot;", "'": "&#39;"
        }[c]));
    }
    function safeHex(h) {
        return /^#[0-9A-Fa-f]{6}$/.test(String(h || "")) ? String(h) : "#8B6B4F";
    }

    function renderVarList() {
        document.getElementById("lotVarList").innerHTML = p.variants.map((vr, i) => `
            <button type="button" class="lot-var-btn ${i === vIdx ? "active" : ""}" data-vi="${i}">
                <span style="display:flex;align-items:center;gap:10px;">
                    <span class="lot-swatch-dot" style="width:14px;height:14px;background:${safeHex(vr.hex)};"></span>
                    <span>${escHtml(vr.cap)} · ${escHtml(vr.color)}</span>
                </span>
                <span class="tabular">${ui.fmtVND(vr.price)}</span>
            </button>`).join("");
        document.querySelectorAll("#lotVarList [data-vi]").forEach(btn => {
            btn.onclick = () => { vIdx = Number(btn.getAttribute("data-vi")); updateUI(); };
        });
    }

    function updateUI() {
        const v = p.variants[vIdx] || p.variants[0];
        const vat = ui.extractVat(v.price, p.vatRate);
        document.getElementById("lotSpecSku").textContent = v.sku;
        document.getElementById("lotMediaSku").textContent = "SKU: " + v.sku;
        document.getElementById("lotMediaTag").textContent = `${p.brand} · ${v.color}`;
        document.getElementById("lotMediaBg").style.background = isFlagship
            ? "radial-gradient(circle at 50% 42%, #8F1822 0%, #520C13 55%, #230407 100%)"
            : "radial-gradient(circle at 50% 42%, #592622 0%, #2C1210 60%, #170908 100%)";
        document.getElementById("lotMediaArt").innerHTML = ui.deviceArtSVG(p.category, safeHex(v.hex), 1.32, 0);
        document.getElementById("lotPrice").textContent = ui.fmtVND(v.price);
        document.getElementById("lotVat").textContent = `Trước thuế: ${ui.fmtVND(vat.beforeVat)} + VAT: ${ui.fmtVND(vat.vatAmount)}`;
        document.getElementById("lotStock").textContent = v.stock > 0 ? `${v.stock} sản phẩm` : "Hết hàng";
        document.getElementById("btnAdd").onclick = () => ui.addVariantToCart(v.variantId, 1);
        document.getElementById("btnBuy").onclick = () => ui.addVariantToCart(v.variantId, 1, '<%= ResolveUrl("~/Checkout.aspx") %>');
        renderVarList();
    }

    updateUI();
})();
</script>
</asp:Content>