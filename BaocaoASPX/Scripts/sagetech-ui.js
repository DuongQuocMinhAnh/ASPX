(function () {
  const PRODUCTS = [
    {
      id: 1,
      name: "iPhone 16 Pro Max",
      category: "PHONE",
      catLabel: "Điện thoại",
      brand: "Apple",
      vatRate: 10,
      year: "2026",
      warranty: "12 tháng chính hãng",
      story: "Chế tác từ khung Titan cấp hàng không vũ trụ cùng chip A18 Pro 3nm. Thiết kế tối giản tuyệt đối, mang lại trải nghiệm nhiếp ảnh 48MP và thời lượng pin dài nhất từng có.",
      heroBg: "radial-gradient(circle at 50% 42%, #8E1F2D 0%, #6D101B 48%, #34080D 100%)",
      cardBg: "radial-gradient(circle at 50% 40%, #83222E 0%, #550E16 100%)",
      specs: {
        "Màn hình": '6.9" Super Retina XDR 120Hz',
        "Chip": "Apple A18 Pro",
        "RAM": "8GB",
        "Camera": "48MP Fusion + Tele 5x / 12MP",
        "Pin & Sạc": "4685 mAh, MagSafe 25W",
        "Hệ điều hành": "iOS 18",
        "Kết nối": "5G, eSIM, IP68"
      },
      variants: [
        { variantId: 1, sku: "IP16PM-256-TITAN", cap: "256GB", color: "Titan Sa Mạc", hex: "#B08D6E", price: 32990000, cost: 27400000, stock: 12 },
        { variantId: 2, sku: "IP16PM-512-BLACK", cap: "512GB", color: "Titan Đen", hex: "#3A3C3B", price: 38990000, cost: 32500000, stock: 5 },
        { variantId: 3, sku: "IP16PM-1TB-NATURAL", cap: "1TB", color: "Titan Tự Nhiên", hex: "#9E9B94", price: 44990000, cost: 37800000, stock: 3 }
      ]
    },
    {
      id: 2,
      name: "Samsung Galaxy S25 Ultra",
      category: "PHONE",
      catLabel: "Điện thoại",
      brand: "Samsung",
      vatRate: 10,
      year: "2026",
      warranty: "12 tháng chính hãng",
      story: "Biểu tượng Android thế hệ mới với viền phẳng sang trọng, bút S-Pen tích hợp liền mạch và cảm biến 200MP sắc nét trong mọi điều kiện ánh sáng.",
      heroBg: "radial-gradient(circle at 50% 42%, #1F6849 0%, #164B34 48%, #092418 100%)",
      cardBg: "radial-gradient(circle at 50% 40%, #236548 0%, #113827 100%)",
      specs: {
        "Màn hình": '6.8" Dynamic AMOLED 2X 120Hz',
        "Chip": "Snapdragon 8 Elite",
        "RAM": "12GB",
        "Camera": "200MP + 50MP + 10MP / 12MP",
        "Pin & Sạc": "5000 mAh, Sạc nhanh 45W",
        "Hệ điều hành": "Android 15 (One UI 7)",
        "Kết nối": "5G, 2 SIM, S-Pen, IP68"
      },
      variants: [
        { variantId: 4, sku: "S25U-256-SAGE", cap: "256GB", color: "Xanh Titan", hex: "#6C8480", price: 29990000, cost: 24200000, stock: 10 },
        { variantId: 5, sku: "S25U-512-BRONZE", cap: "512GB", color: "Nâu Titan", hex: "#8B6B4F", price: 33490000, cost: 27200000, stock: 6 }
      ]
    },
    {
      id: 3,
      name: 'MacBook Air 13" M3',
      category: "LAPTOP",
      catLabel: "Laptop",
      brand: "Apple",
      vatRate: 10,
      year: "2026",
      warranty: "12 tháng chính hãng",
      story: "Mỏng 11.3 mm với vỏ nhôm nguyên khối yên tĩnh tuyệt đối. Sự cân bằng hoàn mỹ giữa tính di động, màn hình Liquid Retina chuẩn màu và 18 giờ làm việc bền bỉ.",
      heroBg: "radial-gradient(circle at 50% 42%, #596D52 0%, #404E3B 48%, #20271D 100%)",
      cardBg: "radial-gradient(circle at 50% 40%, #52644C 0%, #2F3A2B 100%)",
      specs: {
        "Màn hình": '13.6" Liquid Retina',
        "Chip": "Apple M3 8-Core",
        "RAM": "16GB Unified",
        "Camera": "1080p FaceTime HD",
        "Pin & Sạc": "18 giờ, MagSafe 3",
        "Hệ điều hành": "macOS Sequoia",
        "Kết nối": "2x Thunderbolt / Wi-Fi 6E"
      },
      variants: [
        { variantId: 6, sku: "MBA-M3-16-512-SIL", cap: "16GB / 512GB", color: "Bạc (Silver)", hex: "#C8CCC8", price: 31990000, cost: 26800000, stock: 14 },
        { variantId: 7, sku: "MBA-M3-24-512-STAR", cap: "24GB / 512GB", color: "Ánh Sao", hex: "#C8BEA8", price: 36990000, cost: 31200000, stock: 4 }
      ]
    },
    {
      id: 4,
      name: "ASUS Zenbook 14 OLED",
      category: "LAPTOP",
      catLabel: "Laptop",
      brand: "ASUS",
      vatRate: 10,
      year: "2026",
      warranty: "24 tháng chính hãng",
      story: "Màn hình 3K OLED 120Hz rực rỡ trong thân máy chỉ 1.2 kg. Lựa chọn tinh tế cho nhà thiết kế, kế toán và người dùng chuyên nghiệp ưu tiên sự gọn nhẹ.",
      heroBg: "radial-gradient(circle at 50% 42%, #8B6B4F 0%, #5E4634 48%, #2B1F16 100%)",
      cardBg: "radial-gradient(circle at 50% 40%, #7C5F46 0%, #443224 100%)",
      specs: {
        "Màn hình": '14" 3K OLED 120Hz',
        "Chip": "Intel Core Ultra 7",
        "RAM": "16GB / 32GB",
        "Camera": "FHD IR Windows Hello",
        "Pin & Sạc": "75Wh, USB-C 65W",
        "Hệ điều hành": "Windows 11 Home",
        "Kết nối": "2x Thunderbolt 4, HDMI 2.1"
      },
      variants: [
        { variantId: 8, sku: "ZB14-16-512-FOG", cap: "16GB / 512GB", color: "Bạc Sương", hex: "#B9C0B8", price: 27490000, cost: 22900000, stock: 7 },
        { variantId: 9, sku: "ZB14-32-1TB-UMBER", cap: "32GB / 1TB", color: "Nâu Tro", hex: "#6F5B4A", price: 32990000, cost: 27600000, stock: 4 }
      ]
    },
    {
      id: 5,
      name: "Anker Nano II GaN 65W",
      category: "ACCESSORY",
      catLabel: "Phụ kiện",
      brand: "Anker",
      vatRate: 8,
      year: "2026",
      warranty: "18 tháng 1 đổi 1",
      story: "Một củ sạc tối giản thay thế toàn bộ bộ nguồn cồng kềnh. Công nghệ GaN II giúp giảm kích thước đáng kể mà vẫn sạc đầy đồng thời cả MacBook lẫn điện thoại.",
      heroBg: "radial-gradient(circle at 50% 42%, #5A3F40 0%, #342223 50%, #191011 100%)",
      cardBg: "radial-gradient(circle at 50% 40%, #4E3738 0%, #261819 100%)",
      specs: {
        "Pin & Sạc": "GaN II 65W (3 cổng PD 3.0)",
        "Kết nối": "2x USB-C, 1x USB-A"
      },
      variants: [
        { variantId: 10, sku: "ANK-65W-BLK", cap: "65W (3 cổng)", color: "Đen Nhám", hex: "#383B39", price: 990000, cost: 660000, stock: 24 },
        { variantId: 11, sku: "ANK-65W-BRN", cap: "65W (3 cổng)", color: "Nâu Cát", hex: "#97887A", price: 1050000, cost: 690000, stock: 18 }
      ]
    }
  ];

  const ORDERS = [
    { code: "DH-2612-093", createdAt: "2026-12-23T13:10:00", dateLabel: "23/12/2026 13:10", user: "Lê Quốc Bảo", mst: "Khách lẻ", itemsText: "iPhone 16 Pro Max (256GB • Titan Sa Mạc) x1", grandTotal: 32990000, vatRate: 10, cogs: 27400000, pay: "COD", status: "Chờ xác nhận", invoice: "Không yêu cầu" },
    { code: "DH-2612-092", createdAt: "2026-12-23T09:25:00", dateLabel: "23/12/2026 09:25", user: "Trần Thảo Vy", mst: "Khách lẻ", itemsText: "Samsung Galaxy S25 Ultra (512GB • Nâu Titan) x1", grandTotal: 33490000, vatRate: 10, cogs: 27200000, pay: "COD", status: "Đang giao", invoice: "Không yêu cầu" },
    { code: "DH-2612-091", createdAt: "2026-12-22T16:40:00", dateLabel: "22/12/2026 16:40", user: "CTCP Giải pháp Số Mekong", mst: "1501128493", itemsText: 'MacBook Air 13" M3 (16GB/512GB • Bạc) x1', grandTotal: 31990000, vatRate: 10, cogs: 26800000, pay: "VietQR", status: "Hoàn tất", invoice: "Chờ xuất HĐĐT" },
    { code: "DH-2612-090", createdAt: "2026-12-20T14:15:00", dateLabel: "20/12/2026 14:15", user: "Nguyễn Minh Quân", mst: "Khách lẻ", itemsText: "Anker Nano II GaN 65W x2", grandTotal: 1980000, vatRate: 8, cogs: 1320000, pay: "COD", status: "Hoàn tất", invoice: "Bảng kê bán lẻ" },
    { code: "DH-2612-089", createdAt: "2026-12-18T10:05:00", dateLabel: "18/12/2026 10:05", user: "Công ty TNHH Minh Khang", mst: "0316482910", itemsText: "iPhone 16 Pro Max (512GB • Titan Đen) x1", grandTotal: 38990000, vatRate: 10, cogs: 32500000, pay: "VietQR", status: "Hoàn tất", invoice: "Đã xuất (#00412)" }
  ];

  const USERS = [
    { id: 1, name: "Quản trị viên SageTech", email: "admin@sagetech.vn", phone: "0901 000 001", role: "Admin", delivered: 0, cancelled: 0, spent: 0, active: true },
    { id: 2, name: "Nguyễn Minh Quân", email: "minhquan@gmail.com", phone: "0908 456 789", role: "User", delivered: 9, cancelled: 1, spent: 72450000, active: true },
    { id: 3, name: "Công ty TNHH Minh Khang", email: "ketoan@minhkhang.vn", phone: "0283 888 999", role: "User", delivered: 12, cancelled: 0, spent: 264500000, active: true },
    { id: 4, name: "Trần Thảo Vy", email: "thaovy.tran@gmail.com", phone: "0912 345 678", role: "User", delivered: 4, cancelled: 1, spent: 68980000, active: true },
    { id: 5, name: "Phạm Văn Hủy", email: "phamvanhuy@gmail.com", phone: "0988 111 222", role: "User", delivered: 1, cancelled: 4, spent: 990000, active: false }
  ];

  const AUDIT_LOGS = [
    { time: "26/12/2026 16:20", actor: "admin@sagetech.vn", badge: "b-brown", module: "Giao diện", detail: "Áp dụng thiết kế Editorial Spotlight (Ronas IT × SageTech v3.0)" },
    { time: "23/12/2026 10:18", actor: "admin@sagetech.vn", badge: "b-dark", module: "Đơn hàng", detail: "Xác nhận đơn DH-2612-089 → Trừ kho SKU IP16PM-512-BLACK (-1)" },
    { time: "22/12/2026 11:20", actor: "admin@sagetech.vn", badge: "b-danger", module: "Tài khoản", detail: "Khóa tài khoản phamvanhuy@gmail.com do tỉ lệ hủy hàng đạt 80%" }
  ];

  const CART_KEY = "sagetech_cart_v3";
  function loadCart() {
    try { return JSON.parse(localStorage.getItem(CART_KEY)) || []; }
    catch { return []; }
  }
  function saveCart(c) {
    try { localStorage.setItem(CART_KEY, JSON.stringify(c)); } catch {}
    updateCartBadge();
  }
  function updateCartBadge(shouldPop) {
    const el = document.getElementById("stCartCount");
    if (!el) return;
    el.textContent = loadCart().reduce((s, x) => s + x.qty, 0);
    if (shouldPop) {
      el.classList.remove("pop");
      void el.offsetWidth;
      el.classList.add("pop");
    }
  }

  let _revealObserver = null;
  function initScrollReveal(scope) {
    const root = scope || document;
    const nodes = root.querySelectorAll(".ed-reveal:not(.is-visible)");
    if (!nodes.length) return;
    if (!("IntersectionObserver" in window)) {
      nodes.forEach(n => n.classList.add("is-visible"));
      return;
    }
    if (!_revealObserver) {
      _revealObserver = new IntersectionObserver((entries, obs) => {
        entries.forEach(entry => {
          if (entry.isIntersecting) {
            entry.target.classList.add("is-visible");
            obs.unobserve(entry.target);
          }
        });
      }, { threshold: 0.1, rootMargin: "0px 0px -30px 0px" });
    }
    nodes.forEach(n => _revealObserver.observe(n));
  }

  function initHeroParallax(stageEl) {
    if (!stageEl || !window.matchMedia || !window.matchMedia("(pointer: fine)").matches) return;
    let rafId = null;
    let tx = 0, ty = 0, cx = 0, cy = 0;
    function tick() {
      cx += (tx - cx) * 0.08;
      cy += (ty - cy) * 0.08;
      stageEl.style.setProperty("--px", cx.toFixed(2) + "px");
      stageEl.style.setProperty("--py", cy.toFixed(2) + "px");
      if (Math.abs(tx - cx) > 0.05 || Math.abs(ty - cy) > 0.05) {
        rafId = requestAnimationFrame(tick);
      } else {
        rafId = null;
      }
    }
    stageEl.addEventListener("pointermove", e => {
      const rect = stageEl.getBoundingClientRect();
      const nx = (e.clientX - rect.left) / rect.width - 0.5;
      const ny = (e.clientY - rect.top) / rect.height - 0.5;
      tx = nx * 24;
      ty = ny * 16;
      if (!rafId) rafId = requestAnimationFrame(tick);
    }, { passive: true });
    stageEl.addEventListener("pointerleave", () => {
      tx = 0; ty = 0;
      if (!rafId) rafId = requestAnimationFrame(tick);
    });
  }

  function getVariantBg(product, variant) {
    if (!variant || !variant.hex) return product.heroBg;
    return `radial-gradient(circle at 50% 42%, ${variant.hex}55 0%, rgba(0,0,0,0) 56%), ${product.heroBg}`;
  }

  function replayAnim(el, cls) {
    if (!el) return;
    el.classList.remove("is-entering-next", "is-entering-prev", "is-entering-variant", "tick");
    if (el._animTimer) clearTimeout(el._animTimer);
    void el.offsetWidth;
    if (cls) {
      el.classList.add(cls);
      el._animTimer = setTimeout(() => el.classList.remove(cls), 720);
    }
  }
  function fmtVND(n) { return Math.round(n).toLocaleString("vi-VN") + " ₫"; }
  function extractVat(priceInclVat, vatRate) {
    const beforeVat = Math.round(priceInclVat / (1 + vatRate / 100));
    return { beforeVat, vatAmount: priceInclVat - beforeVat };
  }
  function showToast(msg) {
    let t = document.getElementById("stToast");
    if (!t) {
      t = document.createElement("div");
      t.id = "stToast";
      t.className = "st-toast";
      document.body.appendChild(t);
    }
    t.textContent = msg;
    t.classList.add("show");
    clearTimeout(window._stToastTimer);
    window._stToastTimer = setTimeout(() => t.classList.remove("show"), 2600);
  }

  function deviceArtSVG(category, hex, scale, angle) {
    scale = scale || 1; angle = angle || 0;
    if (category === "PHONE") {
      const rot = angle === 1 ? 'transform="rotate(-9 120 130)"' : (angle === 2 ? 'transform="rotate(9 120 130)"' : "");
      return `<svg width="${220 * scale}" height="${250 * scale}" viewBox="0 0 240 260" fill="none">
        <ellipse cx="120" cy="238" rx="68" ry="10" fill="rgba(0,0,0,0.28)"/>
        <g ${rot}>
          <rect x="64" y="16" width="112" height="216" rx="24" fill="${hex}" stroke="rgba(241,222,201,0.55)" stroke-width="2.5"/>
          <rect x="72" y="24" width="96" height="200" rx="18" fill="#171314" opacity="0.9"/>
          ${angle === 1
            ? `<rect x="82" y="36" width="44" height="44" rx="12" fill="rgba(255,255,255,0.08)" stroke="rgba(241,222,201,0.3)"/>
               <circle cx="95" cy="49" r="8" fill="#0B0B0A" stroke="#8C7E74" stroke-width="1.5"/>
               <circle cx="95" cy="67" r="8" fill="#0B0B0A" stroke="#8C7E74" stroke-width="1.5"/>
               <circle cx="114" cy="58" r="8" fill="#0B0B0A" stroke="#8C7E74" stroke-width="1.5"/>`
            : `<rect x="103" y="31" width="34" height="8" rx="4" fill="#050505"/>
               <rect x="78" y="30" width="84" height="188" rx="13" fill="${hex}" opacity="0.3"/>
               <text x="120" y="128" text-anchor="middle" fill="#F1DEC9" font-family="Georgia,serif" font-style="italic" font-size="13" letter-spacing="2" opacity="0.82">SAGETECH</text>`}
        </g>
      </svg>`;
    }
    if (category === "LAPTOP") {
      const rot = angle === 1 ? 'transform="rotate(-5 155 110)"' : (angle === 2 ? 'transform="rotate(5 155 110)"' : "");
      return `<svg width="${300 * scale}" height="${215 * scale}" viewBox="0 0 310 220" fill="none">
        <ellipse cx="155" cy="196" rx="122" ry="11" fill="rgba(0,0,0,0.28)"/>
        <g ${rot}>
          <rect x="52" y="34" width="206" height="132" rx="10" fill="${hex}" stroke="rgba(241,222,201,0.5)" stroke-width="2.5"/>
          <rect x="61" y="43" width="188" height="114" rx="5" fill="#171314"/>
          <rect x="65" y="47" width="180" height="106" rx="4" fill="${hex}" opacity="0.28"/>
          <text x="155" y="106" text-anchor="middle" fill="#F1DEC9" font-family="Georgia,serif" font-style="italic" font-size="15" letter-spacing="3" opacity="0.82">STUDIO</text>
          <path d="M22 170 H288 L272 186 H38 Z" fill="${hex}" stroke="rgba(241,222,201,0.45)" stroke-width="2"/>
        </g>
      </svg>`;
    }
    return `<svg width="${200 * scale}" height="${200 * scale}" viewBox="0 0 220 220" fill="none">
      <ellipse cx="110" cy="192" rx="58" ry="10" fill="rgba(0,0,0,0.28)"/>
      <rect x="58" y="48" width="104" height="122" rx="22" fill="${hex}" stroke="rgba(241,222,201,0.5)" stroke-width="2.5"/>
      <rect x="88" y="88" width="44" height="14" rx="6" fill="#171314" opacity="0.8"/>
      <circle cx="110" cy="130" r="10" fill="#171314" opacity="0.5"/>
    </svg>`;
  }

  // Expose API globally for inline Razor handlers
  window.SageTechUI = {
    PRODUCTS, ORDERS, USERS, AUDIT_LOGS,
    fmtVND, extractVat, deviceArtSVG, showToast,
    loadCart, saveCart, updateCartBadge,
    initScrollReveal, initHeroParallax, getVariantBg, replayAnim,
    addToCart: function (productId, variantIdx) {
      const p = PRODUCTS.find(x => x.id === productId);
      const v = p ? (p.variants[variantIdx] || p.variants[0]) : null;
      if (!p || !v) return false;
      const cart = loadCart();
      const ex = cart.find(c => c.productId === productId && c.variantIdx === variantIdx);
      const nextQty = (ex ? ex.qty : 0) + 1;
      if (nextQty > v.stock) {
        showToast(`Đã đạt giới hạn tồn kho (${v.stock} sản phẩm) cho ${v.sku}`);
        return false;
      }
      if (ex) ex.qty = nextQty; else cart.push({ productId, variantIdx, qty: 1 });
      saveCart(cart);
      updateCartBadge(true);
      // Đồng bộ song song lên Session["Cart"] phía server (Web Forms CartHandler.ashx)
      if (typeof fetch === "function" && v.variantId) {
        fetch("/Handlers/CartHandler.ashx?action=add", {
          method: "POST",
          headers: {
            "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
            "X-Requested-With": "XMLHttpRequest"
          },
          body: `variantId=${encodeURIComponent(v.variantId)}&quantity=1`
        })
          .then(r => r.json())
          .then(res => {
            if (res && typeof res.cartCount === "number") {
              const badge = document.getElementById("stCartCount");
              if (badge) badge.textContent = res.cartCount;
            }
            if (res && res.message) showToast(res.message);
          })
          .catch(() => {
            showToast(`Đã thêm ${p.name} (${v.cap} • ${v.color}) vào giỏ`);
          });
      } else {
        showToast(`Đã thêm ${p.name} (${v.cap} • ${v.color}) vào giỏ`);
      }
      return true;
    },
    addVariantToCart: function (variantId, qty, redirectUrl) {
      return fetch("/Handlers/CartHandler.ashx?action=add", {
        method: "POST",
        headers: {
          "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
          "X-Requested-With": "XMLHttpRequest"
        },
        body: `variantId=${encodeURIComponent(variantId)}&quantity=${encodeURIComponent(qty || 1)}`
      })
        .then(r => r.json())
        .then(res => {
          if (res && typeof res.cartCount === "number") {
            const badge = document.getElementById("stCartCount");
            if (badge) { badge.textContent = res.cartCount; replayAnim(badge, "pop"); }
          }
          if (res && res.success) {
            if (redirectUrl) { location.href = redirectUrl; return; }
            showToast(res.message || "Đã thêm vào giỏ hàng.");
          } else {
            showToast((res && res.message) || "Không thể thêm vào giỏ hàng.");
          }
        })
        .catch(() => showToast("Lỗi kết nối khi thêm giỏ hàng."));
    },
    copyText: function (text, okMsg) {
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(text).then(() => showToast(okMsg || "Đã sao chép!"));
      } else {
        const ta = document.createElement("textarea");
        ta.value = text;
        document.body.appendChild(ta);
        ta.select();
        try { document.execCommand("copy"); showToast(okMsg || "Đã sao chép!"); } catch {}
        document.body.removeChild(ta);
      }
    }
  };

  document.addEventListener("DOMContentLoaded", function () {
    // Ưu tiên đồng bộ badge giỏ hàng từ Session["Cart"] phía server
    if (typeof fetch === "function") {
      fetch("/Handlers/CartHandler.ashx?action=count", { headers: { "X-Requested-With": "XMLHttpRequest" } })
        .then(r => r.ok ? r.json() : null)
        .then(res => {
          const el = document.getElementById("stCartCount");
          if (el && res && typeof res.cartCount === "number") el.textContent = res.cartCount;
        })
        .catch(() => {});
    }
    initScrollReveal(document);
    const hdr = document.querySelector(".st-header.st-header-hero");
    if (hdr) {
      const hero = document.getElementById("heroStage");
      const onScroll = () => {
        const threshold = hero ? Math.max(200, hero.offsetHeight - 80) : 90;
        hdr.classList.toggle("scrolled", window.scrollY > threshold);
      };
      window.addEventListener("scroll", onScroll, { passive: true });
      window.addEventListener("resize", onScroll);
      onScroll();
    }
  });
})();
