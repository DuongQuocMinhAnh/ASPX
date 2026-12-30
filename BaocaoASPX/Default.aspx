<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BaocaoASPX.DefaultPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <!-- FULL-VIEWPORT ADAPTIVE SPOTLIGHT -->
    <section class="ed-hero-stage" id="heroStage">
        <div class="ed-hero-bg active" id="heroBgA"></div>
        <div class="ed-hero-bg" id="heroBgB"></div>
        <div class="ed-hero-orb" aria-hidden="true"></div>

        <div class="ed-tet-layer" aria-hidden="true">
            <span class="ed-tet-petal" style="left:8%;--dur:15s;--delay:0s;--drift:52px;"><svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal pink" style="left:21%;--dur:18s;--delay:2.5s;--drift:-44px;"><svg width="13" height="13" viewBox="0 0 24 24" fill="currentColor"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal" style="left:79%;--dur:14.5s;--delay:3.8s;--drift:-36px;"><svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal pink" style="left:91%;--dur:19s;--delay:6.4s;--drift:-48px;"><svg width="12" height="12" viewBox="0 0 24 24" fill="currentColor"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
        </div>

        <div class="ed-hero-eyebrow">
            <span class="ed-tet-badge"><span id="heroEyebrow">Xuân 2027 · Bộ sưu tập tuyển chọn</span><span aria-hidden="true">✿</span></span>
        </div>

        <div class="ed-hero-center">
            <button class="ed-hero-chevron prev" type="button" id="heroPrev" aria-label="Sản phẩm trước">&#8249;</button>
            <button class="ed-hero-chevron next" type="button" id="heroNext" aria-label="Sản phẩm tiếp">&#8250;</button>
            <h1 class="ed-hero-title" id="heroTitle">SageTech</h1>
            <div class="ed-hero-subtitle" id="heroSub"></div>
            <div class="ed-hero-showcase">
                <div class="ed-hero-peek left" id="heroPeekLeft"></div>
                <div class="ed-hero-device-float"><div class="ed-hero-device" id="heroDevice"></div></div>
                <div class="ed-hero-peek right" id="heroPeekRight"></div>
            </div>
            <div class="ed-hero-counter" id="heroCounter">01 / 01</div>
            <div class="ed-hero-variants" id="heroVariants"></div>
        </div>

        <div class="ed-hero-bar">
            <div>
                <div class="ed-meta-lbl">Giá niêm yết (Đã gồm VAT)</div>
                <div class="ed-meta-val big" id="heroPrice">0 ₫</div>
                <div class="ed-meta-sub" id="heroVatNote"></div>
            </div>
            <div>
                <div class="ed-meta-lbl">Tình trạng kho</div>
                <div class="ed-meta-val" id="heroStock"></div>
                <div class="ed-meta-sub" id="heroSku"></div>
            </div>
            <div>
                <div class="ed-meta-lbl">Thông số nổi bật</div>
                <div class="ed-meta-val" id="heroChip" style="font-size:0.95rem;"></div>
                <div class="ed-meta-sub" id="heroScreen"></div>
            </div>
            <div class="ed-hero-cta-pair">
                <button type="button" class="ed-btn-ghost-light" id="heroAddBtn">Thêm vào giỏ</button>
                <a class="ed-btn-cream" id="heroDetailBtn" href="<%= ResolveUrl("~/Products.aspx") %>">Xem chi tiết &rarr;</a>
            </div>
        </div>

        <nav class="ed-hero-dock" id="heroDock" aria-label="Chuyển nhanh sản phẩm nổi bật"></nav>
    </section>

    <asp:Literal ID="litFlashError" runat="server" />

    <!-- EDITORIAL TẾT 2027 LION DANCE BANNER -->
    <section class="ed-tet-banner-wrap ed-reveal">
        <div class="ed-tet-banner">
            <div class="ed-tet-lion-frame">
                <img src="<%= ResolveUrl("~/Content/images/banners/tet-lion-2027.svg") %>" alt="Đầu Lân Tết Đinh Mùi 2027 - SageTech" />
            </div>
            <div class="ed-tet-banner-copy">
                <div class="ed-tet-banner-eyebrow">✿ Khai Xuân Đinh Mùi 2027 · Lộc Vàng Công Nghệ 🏮</div>
                <h2 class="ed-tet-banner-title">An Khang Thịnh Vượng — Rước Siêu Phẩm Đầu Năm</h2>
                <p class="ed-tet-banner-desc">Không gian tuyển chọn điện thoại, laptop và phụ kiện chính hãng. Giá niêm yết đã gồm VAT, hỗ trợ COD &amp; VietQR.</p>
            </div>
            <div class="ed-tet-banner-cta">
                <a class="ed-btn-cream" href="#collection">Khám phá ngay &rarr;</a>
            </div>
        </div>
    </section>

    <!-- CURATED COLLECTION GRID FROM SQL SERVER -->
    <section class="ed-section" id="collection">
        <div class="ed-section-head ed-reveal">
            <div>
                <div class="ed-eyebrow">Xuân Đinh Mùi 2027 · Dữ liệu trực tiếp từ SQL Server · Giá đã gồm VAT</div>
                <h2>Danh mục thiết bị</h2>
            </div>
            <div class="ed-filter-row">
                <select class="ed-select" id="catSelect" aria-label="Lọc danh mục">
                    <option value="ALL">Tất cả danh mục</option>
                    <asp:Repeater ID="rptCatOptions" runat="server">
                        <ItemTemplate><option value='<%#: Eval("Slug") %>'><%#: Eval("Name") %></option></ItemTemplate>
                    </asp:Repeater>
                </select>
                <select class="ed-select" id="brandSelect" aria-label="Lọc thương hiệu">
                    <option value="ALL">Tất cả hãng</option>
                    <asp:Repeater ID="rptBrandOptions" runat="server">
                        <ItemTemplate><option value='<%#: Eval("BrandName") %>'><%#: Eval("BrandName") %></option></ItemTemplate>
                    </asp:Repeater>
                </select>
                <select class="ed-select" id="sortSelect" aria-label="Sắp xếp theo giá">
                    <option value="default">Nổi bật</option>
                    <option value="price-asc">Giá tăng dần</option>
                    <option value="price-desc">Giá giảm dần</option>
                </select>
            </div>
        </div>
        <div class="ed-grid" id="catalogGrid"></div>
    </section>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
<script>
(function () {
    const ui = window.SageTechUI;
    const products = <%= ProductsJson %>;
    if (!products || !products.length) return;

    const bgA = document.getElementById("heroBgA");
    const bgB = document.getElementById("heroBgB");
    let activeBg = "A";
    let idx = 0;
    const varState = {};
    products.forEach(p => varState[p.id] = 0);

    function pad2(n) { return String(n).padStart(2, "0"); }
    function hexToBg(hex) {
        const c = (hex && /^#[0-9A-Fa-f]{6}$/.test(hex)) ? hex : "#5E4634";
        return `radial-gradient(circle at 50% 42%, ${c} 0%, ${c}CC 46%, #1B1512 100%)`;
    }
    function setStageBg(bgCss, immediate) {
        if (immediate) { bgA.style.background = bgCss; bgA.classList.add("active"); bgB.classList.remove("active"); activeBg = "A"; return; }
        const inc = activeBg === "A" ? bgB : bgA;
        const out = activeBg === "A" ? bgA : bgB;
        inc.style.background = bgCss; inc.classList.add("active"); out.classList.remove("active");
        activeBg = activeBg === "A" ? "B" : "A";
    }
    function renderDock() {
        const dock = document.getElementById("heroDock");
        dock.innerHTML = products.map((p, i) => `<button type="button" class="ed-dock-item ${i === idx ? "active" : ""}" data-idx="${i}"><span class="ed-dock-num">${pad2(i + 1)}</span><span>${p.name}</span></button>`).join("");
        dock.querySelectorAll("[data-idx]").forEach(btn => {
            btn.onclick = () => { idx = Number(btn.getAttribute("data-idx")); renderHero(); };
        });
    }
    function renderHero(immediate) {
        const p = products[idx];
        const prevP = products[(idx - 1 + products.length) % products.length];
        const nextP = products[(idx + 1) % products.length];
        const vIdx = varState[p.id] || 0;
        const v = p.variants[vIdx] || p.variants[0];

        setStageBg(hexToBg(v.tintHex || p.tintHex), immediate);
        document.getElementById("heroEyebrow").textContent = `Tết 2027 · Lot ${pad2(idx + 1)} · ${p.catLabel}`;
        document.getElementById("heroTitle").textContent = p.name;
        document.getElementById("heroSub").textContent = `${p.brand} · ${v.cap} · ${v.color}`;
        document.getElementById("heroCounter").textContent = `${pad2(idx + 1)} / ${pad2(products.length)}`;

        const detailUrl = `<%= ResolveUrl("~/ProductDetail.aspx") %>?id=${p.id}&variantId=${v.variantId}`;
        const heroDev = document.getElementById("heroDevice");
        heroDev.innerHTML = ui.deviceArtSVG(p.category, v.hex, 1.16, 0);
        heroDev.onclick = () => { location.href = detailUrl; };
        const peekL = document.getElementById("heroPeekLeft");
        const peekR = document.getElementById("heroPeekRight");
        peekL.innerHTML = ui.deviceArtSVG(prevP.category, prevP.variants[0].hex, 0.9, 1);
        peekL.onclick = () => { idx = (idx - 1 + products.length) % products.length; renderHero(); };
        peekR.innerHTML = ui.deviceArtSVG(nextP.category, nextP.variants[0].hex, 0.9, 2);
        peekR.onclick = () => { idx = (idx + 1) % products.length; renderHero(); };

        document.getElementById("heroPrice").textContent = ui.fmtVND(v.price);
        const vat = ui.extractVat(v.price, p.vatRate);
        document.getElementById("heroVatNote").textContent = `Trước thuế ${ui.fmtVND(vat.beforeVat)} · VAT ${p.vatRate}%`;
        document.getElementById("heroStock").textContent = `Sẵn kho: ${v.stock}`;
        document.getElementById("heroSku").textContent = v.sku;
        document.getElementById("heroChip").textContent = (p.specs && (p.specs["Chip"] || p.specs["Pin & Sạc"])) || p.catLabel;
        document.getElementById("heroScreen").textContent = (p.specs && (p.specs["Màn hình"] || p.specs["Kết nối"])) || "";
        document.getElementById("heroDetailBtn").href = detailUrl;
        document.getElementById("heroAddBtn").onclick = () => ui.addVariantToCart(v.variantId, 1);

        const capHtml = p.variants.map((vr, i) => `<button type="button" class="ed-cap-dark ${i === vIdx ? "active" : ""}" data-vi="${i}">${vr.cap} · ${vr.color}</button>`).join("");
        document.getElementById("heroVariants").innerHTML = capHtml;
        document.querySelectorAll("#heroVariants [data-vi]").forEach(b => {
            b.onclick = () => { varState[p.id] = Number(b.getAttribute("data-vi")); renderHero(); };
        });
        renderDock();
    }
    function renderGrid() {
        const cat = document.getElementById("catSelect").value;
        const br = document.getElementById("brandSelect").value;
        const sort = document.getElementById("sortSelect").value;
        let list = products.filter(p => (cat === "ALL" || p.categorySlug === cat) && (br === "ALL" || p.brand === br));
        if (sort === "price-asc") list.sort((a, b) => a.variants[0].price - b.variants[0].price);
        if (sort === "price-desc") list.sort((a, b) => b.variants[0].price - a.variants[0].price);

        const grid = document.getElementById("catalogGrid");
        if (!list.length) { grid.innerHTML = `<div style="grid-column:1/-1;padding:40px 0;text-align:center;color:var(--c-taupe);">Không tìm thấy thiết bị phù hợp.</div>`; return; }
        grid.innerHTML = list.map((p, i) => {
            const v = p.variants[0];
            return `<a class="ed-card ed-reveal" href="<%= ResolveUrl("~/ProductDetail.aspx") %>?id=${p.id}&variantId=${v.variantId}">
                <div class="ed-card-media" style="background:${hexToBg(p.tintHex)};">
                    <span class="ed-lot-tag">Lot ${pad2(i + 1)}</span>
                    ${ui.deviceArtSVG(p.category, v.hex, 0.78, 0)}
                    <span class="ed-vat-tag">VAT ${p.vatRate}%</span>
                </div>
                <div class="ed-card-meta"><span>${p.brand} · ${p.catLabel}</span><span>${p.variants.length} phiên bản</span></div>
                <h3 class="ed-card-title">${p.name}</h3>
                <p class="ed-card-story">${p.story}</p>
                <div class="ed-card-bottom"><span class="ed-card-price">${ui.fmtVND(v.price)}</span><span class="ed-card-link">Xem chi tiết &rarr;</span></div>
            </a>`;
        }).join("");
        ui.initScrollReveal(grid);
    }

    document.getElementById("heroPrev").onclick = () => { idx = (idx - 1 + products.length) % products.length; renderHero(); };
    document.getElementById("heroNext").onclick = () => { idx = (idx + 1) % products.length; renderHero(); };
    document.getElementById("catSelect").onchange = renderGrid;
    document.getElementById("brandSelect").onchange = renderGrid;
    document.getElementById("sortSelect").onchange = renderGrid;
    renderHero(true);
    renderGrid();
})();
</script>
</asp:Content>
