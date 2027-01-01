<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BaocaoASPX.DefaultPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <!-- FULL-VIEWPORT ADAPTIVE SPOTLIGHT -->
    <section class="ed-hero-stage" id="heroStage">
        <div class="ed-hero-bg active" id="heroBgA"></div>
        <div class="ed-hero-bg" id="heroBgB"></div>

        <!-- Hanging red-gold Tết lanterns (font Inter chuẩn dấu tiếng Việt) -->
        <div class="ed-tet-hanging-lantern left" aria-hidden="true">
            <svg width="62" height="152" viewBox="0 0 62 152" fill="none">
                <line x1="31" y1="0" x2="31" y2="30" stroke="#F4D58D" stroke-width="2" />
                <rect x="21" y="28" width="20" height="7" rx="2" fill="#D4A143" />
                <ellipse cx="31" cy="64" rx="25" ry="29" fill="#A61822" stroke="#F4D58D" stroke-width="1.8" />
                <ellipse cx="31" cy="64" rx="13" ry="29" fill="none" stroke="rgba(244,213,141,0.45)" stroke-width="1.1" />
                <text x="31" y="68" text-anchor="middle" fill="#FCEEC8" font-family="Inter, 'Segoe UI', Arial, sans-serif" font-size="12" font-weight="700" letter-spacing="0.5">TẾT</text>
                <rect x="21" y="91" width="20" height="7" rx="2" fill="#D4A143" />
                <line x1="31" y1="98" x2="31" y2="130" stroke="#D4A143" stroke-width="2" />
                <line x1="25" y1="109" x2="21" y2="140" stroke="#F4D58D" stroke-width="1.6" />
                <line x1="31" y1="113" x2="31" y2="146" stroke="#E0433E" stroke-width="2" />
                <line x1="37" y1="109" x2="41" y2="140" stroke="#F4D58D" stroke-width="1.6" />
            </svg>
        </div>
        <div class="ed-tet-hanging-lantern right" aria-hidden="true">
            <svg width="62" height="152" viewBox="0 0 62 152" fill="none">
                <line x1="31" y1="0" x2="31" y2="30" stroke="#F4D58D" stroke-width="2" />
                <rect x="21" y="28" width="20" height="7" rx="2" fill="#D4A143" />
                <ellipse cx="31" cy="64" rx="25" ry="29" fill="#A61822" stroke="#F4D58D" stroke-width="1.8" />
                <ellipse cx="31" cy="64" rx="13" ry="29" fill="none" stroke="rgba(244,213,141,0.45)" stroke-width="1.1" />
                <text x="31" y="68" text-anchor="middle" fill="#FCEEC8" font-family="Inter, 'Segoe UI', Arial, sans-serif" font-size="12" font-weight="700" letter-spacing="0.5">LỘC</text>
                <rect x="21" y="91" width="20" height="7" rx="2" fill="#D4A143" />
                <line x1="31" y1="98" x2="31" y2="130" stroke="#D4A143" stroke-width="2" />
                <line x1="25" y1="109" x2="21" y2="140" stroke="#F4D58D" stroke-width="1.6" />
                <line x1="31" y1="113" x2="31" y2="146" stroke="#E0433E" stroke-width="2" />
                <line x1="37" y1="109" x2="41" y2="140" stroke="#F4D58D" stroke-width="1.6" />
            </svg>
        </div>

        <div class="ed-tet-layer" aria-hidden="true">
            <span class="ed-tet-petal" style="left:8%;--dur:15s;--delay:0s;--drift:52px;"><svg width="18" height="18" viewBox="0 0 24 24" fill="#F4C55E"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal pink" style="left:21%;--dur:18s;--delay:2.5s;--drift:-44px;"><svg width="15" height="15" viewBox="0 0 24 24" fill="#F9B8C0"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal" style="left:36%;--dur:16s;--delay:1.8s;--drift:46px;"><svg width="16" height="16" viewBox="0 0 24 24" fill="#F7D070"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal" style="left:64%;--dur:17s;--delay:4.2s;--drift:-50px;"><svg width="14" height="14" viewBox="0 0 24 24" fill="#F4C55E"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal" style="left:79%;--dur:14.5s;--delay:3.8s;--drift:-36px;"><svg width="16" height="16" viewBox="0 0 24 24" fill="#F7D070"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
            <span class="ed-tet-petal pink" style="left:91%;--dur:19s;--delay:6.4s;--drift:-48px;"><svg width="14" height="14" viewBox="0 0 24 24" fill="#F9B8C0"><path d="M12 2c1.8 0 3.1 2.2 2.4 4.2 1.9-1.1 4.4-.5 4.9 1.2s-1.2 3.6-3.2 3.5c1.8 1.2 2.2 3.7.8 4.8s-3.9-.1-4.9-2c-1 1.9-3.5 3.1-4.9 2s-1-3.6.8-4.8c-2 .1-3.7-1.8-3.2-3.5s3-2.3 4.9-1.2C8.9 4.2 10.2 2 12 2z"/></svg></span>
        </div>

        <div class="ed-hero-eyebrow">
            <span class="ed-tet-ribbon">🏮 <span id="heroEyebrow">Xuân Đinh Mùi 2027 · Bộ sưu tập tuyển chọn</span> 🧧 ✿</span>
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

        <!-- Animated 4-legged Tết Lion prancing left <-> right across the hero cover -->
        <div class="ed-hero-lion-track" aria-hidden="true">
            <div class="ed-hero-lion-walker">
                <div class="ed-hero-lion-body">
                    <svg width="116" height="78" viewBox="0 0 130 88" fill="none">
                        <!-- Ground shadow -->
                        <ellipse class="lion-ground-shadow" cx="64" cy="82" rx="44" ry="5" fill="rgba(0,0,0,0.42)" />

                        <!-- Back legs (far side) -->
                        <g class="lion-leg-b">
                            <path d="M36 56 L30 74 L36 78 L42 74 L43 58 Z" fill="#8C121A" stroke="#F4D58D" stroke-width="1.3" />
                            <ellipse cx="34" cy="77" rx="5.5" ry="3.2" fill="#F4D58D" />
                        </g>
                        <g class="lion-leg-a">
                            <path d="M74 56 L70 74 L76 78 L82 74 L81 58 Z" fill="#8C121A" stroke="#F4D58D" stroke-width="1.3" />
                            <ellipse cx="75" cy="77" rx="5.5" ry="3.2" fill="#F4D58D" />
                        </g>

                        <!-- Wagging tail -->
                        <g class="lion-tail">
                            <path d="M24 44 C 10 38, 6 24, 14 18 C 19 14, 24 20, 20 26" stroke="#D4A143" stroke-width="4" stroke-linecap="round" fill="none" />
                            <circle cx="13" cy="18" r="5.5" fill="#F6D47A" stroke="#B81D26" stroke-width="1.5" />
                        </g>

                        <!-- Flowing Lion costume body -->
                        <path d="M24 46 C 32 30, 62 28, 84 36 C 90 42, 88 58, 76 61 C 58 65, 34 64, 24 54 Z" fill="#C21F2A" stroke="#F4D58D" stroke-width="2" />
                        <!-- Gold dorsal scales & festive trim -->
                        <path d="M30 42 Q 42 35 54 39 Q 66 34 78 40" stroke="#F6D47A" stroke-width="2.4" stroke-linecap="round" fill="none" />
                        <path d="M26 54 Q 36 59 46 55 Q 56 60 66 56 Q 76 60 84 55" stroke="#F6D47A" stroke-width="2.2" fill="none" />
                        <circle cx="44" cy="48" r="3" fill="#F6D47A" opacity="0.85" />
                        <circle cx="58" cy="47" r="3" fill="#F6D47A" opacity="0.85" />
                        <circle cx="71" cy="48" r="3" fill="#F6D47A" opacity="0.85" />

                        <!-- Front legs (near side) -->
                        <g class="lion-leg-a">
                            <path d="M44 57 L40 75 L46 79 L52 75 L52 58 Z" fill="#B51B25" stroke="#F4D58D" stroke-width="1.4" />
                            <ellipse cx="46" cy="78" rx="6" ry="3.4" fill="#FCEEC8" stroke="#D4A143" stroke-width="1.2" />
                        </g>
                        <g class="lion-leg-b">
                            <path d="M80 56 L84 74 L90 78 L95 73 L88 56 Z" fill="#B51B25" stroke="#F4D58D" stroke-width="1.4" />
                            <ellipse cx="90" cy="77" rx="6" ry="3.4" fill="#FCEEC8" stroke="#D4A143" stroke-width="1.2" />
                        </g>

                        <!-- Expressive Lion Head -->
                        <g class="lion-head">
                            <!-- Fluffy gold mane -->
                            <circle cx="88" cy="36" r="19" fill="#F4C55E" opacity="0.92" />
                            <circle cx="80" cy="24" r="6" fill="#FCEEC8" />
                            <circle cx="96" cy="22" r="6" fill="#FCEEC8" />
                            <!-- Horn -->
                            <path d="M98 18 L106 8 L105 21 Z" fill="#F6D47A" stroke="#8C121A" stroke-width="1.2" />
                            <!-- Red face -->
                            <ellipse cx="99" cy="38" rx="17" ry="15" fill="#C9202B" stroke="#F6D47A" stroke-width="1.8" />
                            <!-- Forehead gold swirl -->
                            <circle cx="96" cy="29" r="4" fill="#F6D47A" />
                            <!-- Big lively eye -->
                            <ellipse cx="105" cy="35" rx="4.6" ry="5" fill="#FFFDF5" />
                            <circle cx="106.5" cy="35" r="2.4" fill="#1C0C0D" />
                            <circle cx="107.4" cy="33.8" r="0.9" fill="#FFFFFF" />
                            <!-- Snout & joyful mouth -->
                            <ellipse cx="114" cy="42" rx="6" ry="4.5" fill="#F6D47A" stroke="#8C121A" stroke-width="1.2" />
                            <path d="M108 46 Q 114 51 119 46" stroke="#3B080C" stroke-width="2" stroke-linecap="round" fill="none" />
                            <!-- Ear -->
                            <ellipse cx="89" cy="25" rx="5.5" ry="4" transform="rotate(-24 89 25)" fill="#E02B36" stroke="#F6D47A" stroke-width="1.4" />
                        </g>
                    </svg>
                </div>
            </div>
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

    <!-- FESTIVE RED-GOLD MARQUEE STRIP -->
    <div class="ed-tet-festive-bar" aria-label="Không khí Tết Đinh Mùi 2027">
        <span>🏮 Xuân Đinh Mùi 2027</span>
        <span>·</span>
        <span>🌸 An Khang Thịnh Vượng</span>
        <span>·</span>
        <span>🧧 Ưu đãi đầu năm · Giá đã gồm VAT</span>
        <span>·</span>
        <span>✨ Giao COD &amp; VietQR nhanh chóng</span>
    </div>

    <asp:Literal ID="litFlashError" runat="server" />

    <!-- EDITORIAL TẾT 2027 LION DANCE BANNER -->
    <section class="ed-tet-banner-wrap ed-reveal">
        <div class="ed-tet-banner">
            <div class="ed-tet-lion-frame" id="tetLionDance" title="Nhấn để xem Lân nhảy múa chúc xuân!">
                <span class="ed-tet-lion-spark s1" aria-hidden="true">✨</span>
                <span class="ed-tet-lion-spark s2" aria-hidden="true">🧧</span>
                <span class="ed-tet-lion-spark s3" aria-hidden="true">✿</span>
                <img src="<%= ResolveUrl("~/Content/images/banners/tet-lion-2027.svg") %>" alt="Đầu Lân Tết Đinh Mùi 2027 - SageTech" />
            </div>
            <div class="ed-tet-banner-copy">
                <div class="ed-tet-banner-eyebrow">✿ Khai Xuân Đinh Mùi 2027 · Lộc Vàng Công Nghệ 🏮</div>
                <h2 class="ed-tet-banner-title">An Khang Thịnh Vượng — Rước Siêu Phẩm Đầu Năm</h2>
                <p class="ed-tet-banner-desc">Không gian tuyển chọn điện thoại, laptop và phụ kiện chính hãng. Giá niêm yết đã gồm VAT, hỗ trợ COD &amp; VietQR.</p>
            </div>
            <div class="ed-tet-banner-cta">
                <a class="ed-btn-cream" href="#collection">🧧 Khám phá ngay &rarr;</a>
            </div>
        </div>
    </section>

    <!-- CURATED COLLECTION GRID FROM SQL SERVER -->
    <section class="ed-section" id="collection">
        <div class="ed-section-head ed-reveal">
            <div>
                <div class="ed-eyebrow">🏮 Xuân Đinh Mùi 2027 · Dữ liệu trực tiếp từ SQL Server · Giá đã gồm VAT 🧧</div>
                <h2>Danh mục thiết bị ✿</h2>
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

    const FEATURED_HERO_IMG = '<%= ResolveUrl("~/Content/images/products/hero-tet-iphone.jpg") %>';
    const HERO_PALETTES = [
        "radial-gradient(circle at 50% 42%, #8F1822 0%, #570D14 55%, #240407 100%)",
        "radial-gradient(circle at 50% 42%, #6E1B24 0%, #3F1016 55%, #1D0609 100%)",
        "radial-gradient(circle at 50% 42%, #692420 0%, #3D1614 55%, #1D0A09 100%)",
        "radial-gradient(circle at 50% 42%, #7A1A20 0%, #480E13 55%, #210507 100%)",
        "radial-gradient(circle at 50% 42%, #5C221E 0%, #351311 55%, #190908 100%)"
    ];
    const CARD_PALETTES = [
        "radial-gradient(circle at 50% 38%, #73161E 0%, #380A0F 100%)",
        "radial-gradient(circle at 50% 38%, #4F2320 0%, #24100E 100%)",
        "radial-gradient(circle at 50% 38%, #3B4736 0%, #1C231A 100%)",
        "radial-gradient(circle at 50% 38%, #5A3A28 0%, #281911 100%)",
        "radial-gradient(circle at 50% 38%, #463632 0%, #1F1715 100%)"
    ];

    function pad2(n) { return String(n).padStart(2, "0"); }
    function escHtml(s) {
        return String(s == null ? "" : s).replace(/[&<>"']/g, c => ({
            "&": "&amp;", "<": "&lt;", ">": "&gt;", "\"": "&quot;", "'": "&#39;"
        }[c]));
    }
    function safeHex(h) {
        return /^#[0-9A-Fa-f]{6}$/.test(String(h || "")) ? String(h) : "#8B6B4F";
    }
    function isFlagship(p, index) { return index === 0 || (p && p.name && p.name.toLowerCase().includes("iphone")); }
    function triggerAnim(el, cls) {
        if (!el || !cls) return;
        el.classList.remove("is-entering-next", "is-entering-prev");
        void el.offsetWidth;
        el.classList.add(cls);
    }
    function setStageBg(bgCss, immediate) {
        if (immediate) { bgA.style.background = bgCss; bgA.classList.add("active"); bgB.classList.remove("active"); activeBg = "A"; return; }
        const inc = activeBg === "A" ? bgB : bgA;
        const out = activeBg === "A" ? bgA : bgB;
        inc.style.background = bgCss; inc.classList.add("active"); out.classList.remove("active");
        activeBg = activeBg === "A" ? "B" : "A";
    }
    function goSlide(delta) {
        idx = (idx + delta + products.length) % products.length;
        renderHero(false, delta >= 0 ? "is-entering-next" : "is-entering-prev");
    }
    function renderDock() {
        const dock = document.getElementById("heroDock");
        dock.innerHTML = products.map((p, i) => `<button type="button" class="ed-dock-item ${i === idx ? "active" : ""}" data-idx="${i}"><span class="ed-dock-num">${pad2(i + 1)}</span><span>${escHtml(p.name)}</span></button>`).join("");
        dock.querySelectorAll("[data-idx]").forEach(btn => {
            btn.onclick = () => {
                const target = Number(btn.getAttribute("data-idx"));
                if (target === idx) return;
                const dirCls = target > idx ? "is-entering-next" : "is-entering-prev";
                idx = target;
                renderHero(false, dirCls);
            };
        });
    }
    function renderHero(immediate, animCls) {
        const p = products[idx];
        const prevIdx = (idx - 1 + products.length) % products.length;
        const nextIdx = (idx + 1) % products.length;
        const prevP = products[prevIdx];
        const nextP = products[nextIdx];
        const vIdx = varState[p.id] || 0;
        const v = p.variants[vIdx] || p.variants[0];

        setStageBg(HERO_PALETTES[idx % HERO_PALETTES.length], immediate);
        const titleEl = document.getElementById("heroTitle");
        const subEl = document.getElementById("heroSub");
        document.getElementById("heroEyebrow").textContent = isFlagship(p, idx)
            ? `Chủ đề Tết 2027 · Lot ${pad2(idx + 1)} · ${p.catLabel}`
            : `Tết 2027 · Lot ${pad2(idx + 1)} · ${p.catLabel}`;
        titleEl.textContent = p.name;
        subEl.textContent = `${p.brand} · ${v.cap} · ${v.color}`;
        document.getElementById("heroCounter").textContent = `${pad2(idx + 1)} / ${pad2(products.length)}`;

        const detailUrl = `<%= ResolveUrl("~/ProductDetail.aspx") %>?id=${p.id}&variantId=${v.variantId}`;
        const heroDev = document.getElementById("heroDevice");
        heroDev.innerHTML = ui.deviceArtSVG(p.category, safeHex(v.hex), 1.18, 0);
        heroDev.onclick = () => { location.href = detailUrl; };

        if (animCls) {
            triggerAnim(titleEl, animCls);
            triggerAnim(subEl, animCls);
            triggerAnim(heroDev, animCls);
        }

        const peekL = document.getElementById("heroPeekLeft");
        const peekR = document.getElementById("heroPeekRight");
        peekL.innerHTML = ui.deviceArtSVG(prevP.category, safeHex(prevP.variants[0].hex), 0.85, 1);
        peekL.onclick = () => goSlide(-1);
        peekR.innerHTML = ui.deviceArtSVG(nextP.category, safeHex(nextP.variants[0].hex), 0.85, 2);
        peekR.onclick = () => goSlide(1);

        const priceEl = document.getElementById("heroPrice");
        priceEl.textContent = ui.fmtVND(v.price);
        if (!immediate && ui.replayAnim) ui.replayAnim(priceEl, "tick");

        const vat = ui.extractVat(v.price, p.vatRate);
        document.getElementById("heroVatNote").textContent = `Trước thuế ${ui.fmtVND(vat.beforeVat)} · VAT ${p.vatRate}%`;
        document.getElementById("heroStock").textContent = `Sẵn kho: ${v.stock}`;
        document.getElementById("heroSku").textContent = v.sku;
        document.getElementById("heroChip").textContent = (p.specs && (p.specs["Chip"] || p.specs["Pin & Sạc"])) || p.catLabel;
        document.getElementById("heroScreen").textContent = (p.specs && (p.specs["Màn hình"] || p.specs["Kết nối"])) || "";
        document.getElementById("heroDetailBtn").href = detailUrl;
        document.getElementById("heroAddBtn").onclick = () => ui.addVariantToCart(v.variantId, 1);

        const capHtml = p.variants.map((vr, i) => `<button type="button" class="ed-cap-dark ${i === vIdx ? "active" : ""}" data-vi="${i}">${escHtml(vr.cap)} · ${escHtml(vr.color)}</button>`).join("");
        document.getElementById("heroVariants").innerHTML = capHtml;
        document.querySelectorAll("#heroVariants [data-vi]").forEach(b => {
            b.onclick = () => { varState[p.id] = Number(b.getAttribute("data-vi")); renderHero(false, "is-entering-next"); };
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
            const flagship = isFlagship(p, i);
            const mediaContent = ui.deviceArtSVG(p.category, safeHex(v.hex), flagship ? 0.84 : 0.78, 0);
            return `<a class="ed-card ed-reveal ${flagship ? "ed-card-featured" : ""}" href="<%= ResolveUrl("~/ProductDetail.aspx") %>?id=${p.id}&variantId=${v.variantId}">
                <div class="ed-card-media" style="background:${CARD_PALETTES[i % CARD_PALETTES.length]};">
                    <span class="ed-lot-tag">Lot ${pad2(i + 1)}</span>
                    ${flagship ? `<span class="ed-card-featured-badge">★ Chủ đề Tết 2027</span>` : ""}
                    ${mediaContent}
                    <span class="ed-vat-tag">VAT ${escHtml(p.vatRate)}%</span>
                </div>
                <div class="ed-card-meta"><span>${escHtml(p.brand)} · ${escHtml(p.catLabel)}</span><span>${p.variants.length} phiên bản</span></div>
                <h3 class="ed-card-title">${escHtml(p.name)}</h3>
                <p class="ed-card-story">${escHtml(p.story)}</p>
                <div class="ed-card-bottom"><span class="ed-card-price">${ui.fmtVND(v.price)}</span><span class="ed-card-link">Xem chi tiết &rarr;</span></div>
            </a>`;
        }).join("");
        ui.initScrollReveal(grid);
    }

    document.getElementById("heroPrev").onclick = () => goSlide(-1);
    document.getElementById("heroNext").onclick = () => goSlide(1);
    document.addEventListener("keydown", e => {
        if (e.target && /INPUT|TEXTAREA|SELECT/.test(e.target.tagName)) return;
        if (e.key === "ArrowLeft") goSlide(-1);
        if (e.key === "ArrowRight") goSlide(1);
    });
    document.getElementById("catSelect").onchange = renderGrid;
    document.getElementById("brandSelect").onchange = renderGrid;
    document.getElementById("sortSelect").onchange = renderGrid;

    const lionEl = document.getElementById("tetLionDance");
    if (lionEl) {
        lionEl.onclick = () => {
            lionEl.classList.remove("is-cheering");
            void lionEl.offsetWidth;
            lionEl.classList.add("is-cheering");
            if (ui && ui.showToast) ui.showToast("🦁 Chúc mừng năm mới 2027 — An Khang Thịnh Vượng! 🧧");
            setTimeout(() => lionEl.classList.remove("is-cheering"), 900);
        };
    }

    renderHero(true);
    renderGrid();
})();
</script>
</asp:Content>