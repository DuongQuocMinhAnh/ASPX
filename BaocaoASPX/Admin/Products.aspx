<%@ Page Title="Sản phẩm & Biến thể" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="BaocaoASPX.Admin.ProductsPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Sản phẩm &amp; Biến thể SKU</h1>
            <p>Form nhập liệu phía trên (có thể thu gọn) giúp bảng 13 cột bên dưới rộng 100% màn hình.</p>
        </div>
        <button type="button" class="btn btn-brown btn-sm" id="btnToggleForm">▲ Thu gọn form nhập</button>
    </div>

    <asp:Literal ID="litAlert" runat="server" />

    <section class="entry-top-card">
        <div class="entry-top-header" id="entryHeader">
            <h3><asp:Literal ID="litFormTitle" runat="server" Text="+ Nhập thông tin sản phẩm & biến thể mới" /> <span class="badge b-brown-solid">Full Width</span></h3>
            <span style="font-size:0.76rem;color:var(--c-brown-dark);font-weight:600;">Nhấn để thu gọn / mở rộng</span>
        </div>
        <div class="entry-top-body" id="entryBody">
            <asp:HiddenField ID="hfEditVariantId" runat="server" />
            <div class="entry-row-grid">
                <div class="upload-box">
                    <div class="upload-preview" id="imgPreview"><asp:Literal ID="litImgPreview" runat="server" Text="Chưa có ảnh" /></div>
                    <asp:FileUpload ID="fuImage" runat="server" accept=".jpg,.jpeg,.png,.webp" Style="width:100%;font-size:0.74rem;padding:4px;" />
                    <asp:TextBox ID="txtImageUrl" runat="server" placeholder="Hoặc dán URL ảnh..." Style="width:100%;font-size:0.75rem;padding:5px 8px;" />
                    <small style="color:var(--muted);font-size:0.7rem;">JPG/PNG/WEBP ≤ 5MB</small>
                </div>
                <div>
                    <div class="form-section-title">1. Thông tin chung &amp; Editorial Story</div>
                    <div class="form-grid-4">
                        <div class="form-group"><label>Danh mục *</label><asp:DropDownList ID="ddlCategory" runat="server" /></div>
                        <div class="form-group"><label>Hãng *</label><asp:DropDownList ID="ddlBrand" runat="server" /></div>
                        <div class="form-group"><label>Tên sản phẩm *</label><asp:TextBox ID="txtProductName" runat="server" placeholder="VD: iPhone 16 Pro Max" /></div>
                        <div class="form-group"><label>Mã SKU *</label><asp:TextBox ID="txtSku" runat="server" placeholder="VD: IP16PM-1TB-BLK" /></div>
                    </div>
                    <div class="form-grid-3">
                        <div class="form-group" style="grid-column:span 2;"><label>Mô tả ngắn (Editorial Story)</label><asp:TextBox ID="txtStory" runat="server" placeholder="Khung titan nguyên khối..." /></div>
                        <div class="form-group"><label>Bảo hành &amp; VAT</label>
                            <div style="display:flex;gap:6px;">
                                <asp:TextBox ID="txtWarranty" runat="server" Text="12 tháng chính hãng" Style="width:60%;" />
                                <asp:DropDownList ID="ddlVat" runat="server" Style="width:40%;">
                                    <asp:ListItem Value="10" Text="10%" />
                                    <asp:ListItem Value="8" Text="8%" />
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="form-section-title">2. Thông số kỹ thuật</div>
                    <div class="form-grid-4">
                        <div class="form-group"><label>Màn hình</label><asp:TextBox ID="txtScreen" runat="server" placeholder='6.9" OLED 120Hz' /></div>
                        <div class="form-group"><label>Chip CPU</label><asp:TextBox ID="txtChip" runat="server" placeholder="Apple A18 Pro" /></div>
                        <div class="form-group"><label>RAM</label><asp:TextBox ID="txtRam" runat="server" placeholder="8GB" /></div>
                        <div class="form-group"><label>Camera</label><asp:TextBox ID="txtCamera" runat="server" placeholder="48MP + Tele 5x" /></div>
                    </div>
                    <div class="form-grid-3">
                        <div class="form-group"><label>Pin &amp; Sạc</label><asp:TextBox ID="txtBattery" runat="server" placeholder="4685 mAh, 25W" /></div>
                        <div class="form-group"><label>Hệ điều hành</label><asp:TextBox ID="txtOs" runat="server" placeholder="iOS 18" /></div>
                        <div class="form-group"><label>Kết nối / IP68</label><asp:TextBox ID="txtConn" runat="server" placeholder="5G, eSIM, IP68" /></div>
                    </div>
                    <div class="form-section-title">3. Biến thể Màu sắc, Giá &amp; Nhập kho</div>
                    <div class="form-grid-4">
                        <div class="form-group"><label>Dung lượng *</label><asp:TextBox ID="txtCapacity" runat="server" placeholder="256GB" /></div>
                        <div class="form-group"><label>Tên màu *</label><asp:TextBox ID="txtColorName" runat="server" placeholder="Titan Đen" /></div>
                        <div class="form-group"><label>Giá vốn *</label><asp:TextBox ID="txtCost" runat="server" TextMode="Number" placeholder="27400000" /></div>
                        <div class="form-group"><label>Giá bán (Gồm VAT) *</label><asp:TextBox ID="txtSalePrice" runat="server" TextMode="Number" placeholder="32990000" /></div>
                    </div>
                    <div style="display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:10px;padding-top:6px;">
                        <div style="display:flex;align-items:center;gap:8px;flex-wrap:wrap;">
                            <label style="font-size:0.78rem;font-weight:700;">SL tồn/nhập:</label>
                            <asp:TextBox ID="txtStock" runat="server" TextMode="Number" Text="10" Style="width:88px;" />
                            <label style="font-size:0.78rem;font-weight:700;">Màu HEX:</label>
                            <asp:TextBox ID="txtColorHex" runat="server" Text="#8B6B4F" Style="width:92px;" />
                            <label style="font-size:0.78rem;font-weight:700;">Nền HEX:</label>
                            <asp:TextBox ID="txtTintHex" runat="server" Text="#5E4634" Style="width:92px;" />
                        </div>
                        <div style="display:flex;gap:8px;">
                            <asp:Button ID="btnReset" runat="server" Text="Làm mới" CssClass="btn btn-outline" OnClick="btnReset_Click" CausesValidation="false" />
                            <asp:Button ID="btnSave" runat="server" Text="+ Lưu & Đẩy lên Storefront" CssClass="btn btn-brown" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <div class="filter-toolbar">
        <asp:DropDownList ID="ddlFilterCat" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
        <asp:TextBox ID="txtSearch" runat="server" placeholder="Tìm tên sản phẩm, mã SKU, hãng..." Style="flex:1;min-width:220px;" />
        <asp:Button ID="btnSearch" runat="server" Text="Lọc" CssClass="btn btn-primary btn-sm" OnClick="Filter_Changed" CausesValidation="false" />
        <span class="badge b-brown"><asp:Literal ID="litCount" runat="server" Text="0 biến thể" /></span>
    </div>

    <div class="table-wrap table-scroll-13">
        <table>
            <thead>
                <tr>
                    <th>Ảnh</th><th>Mã SKU</th><th>Tên sản phẩm</th><th>Hãng / Loại</th><th>Màn hình &amp; Chip</th>
                    <th>RAM / Camera / Pin</th><th>Dung lượng</th><th>Màu sắc</th><th>Giá vốn</th>
                    <th>Giá bán (Gồm VAT)</th><th>VAT</th><th>Tồn</th><th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptVariants" runat="server" OnItemCommand="rptVariants_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><div class="thumb-cell"><%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("ImageUrl"))) ? "<img src=\"" + Server.HtmlEncode(ResolveUrl(Convert.ToString(Eval("ImageUrl")))) + "\" alt=\"" + Server.HtmlEncode(Convert.ToString(Eval("SKU"))) + "\" onerror=\"this.style.display='none';this.nextElementSibling.style.display='inline';\" /><span style=\"display:none;font-size:0.64rem;font-weight:700;color:var(--c-brown-dark);\">" + Server.HtmlEncode(Convert.ToString(Eval("BrandName"))) + "</span>" : "<span style=\"font-size:0.64rem;font-weight:700;color:var(--c-brown-dark);\">" + Server.HtmlEncode(Convert.ToString(Eval("BrandName"))) + "</span>" %></div></td>
                            <td><span class="code-tag"><%#: Eval("SKU") %></span></td>
                            <td><strong><%#: Eval("ProductName") %></strong><br /><small style="color:var(--muted);"><%#: Eval("WarrantyText") %></small></td>
                            <td><strong style="color:var(--c-brown-dark);"><%#: Eval("BrandName") %></strong><br /><small><%#: Eval("CategoryName") %></small></td>
                            <td style="font-size:0.78rem;"><%#: Eval("SpecScreen") %><br /><span style="color:var(--muted);"><%#: Eval("SpecChip") %></span></td>
                            <td style="font-size:0.78rem;"><%#: Eval("SpecRam") %> · <%#: Eval("SpecCamera") %><br /><span style="color:var(--muted);"><%#: Eval("SpecBattery") %></span></td>
                            <td><strong><%#: Eval("Capacity") %></strong></td>
                            <td style="white-space:nowrap;"><span style='<%# "display:inline-block;width:11px;height:11px;border-radius:50%;background:" + Server.HtmlEncode(Convert.ToString(Eval("ColorHex"))) + ";border:1px solid #777;margin-right:5px;vertical-align:middle;" %>'></span><%#: Eval("ColorName") %></td>
                            <td style="color:var(--muted);white-space:nowrap;"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("CostPrice"))) %></td>
                            <td style="white-space:nowrap;"><strong style="color:var(--c-brown-dark);"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("SalePriceInclVat"))) %></strong></td>
                            <td><%# string.Format("{0:0.##}%", Eval("VatRate")) %></td>
                            <td><span class='<%# "badge " + (Convert.ToInt32(Eval("StockQty")) <= 4 ? "b-danger" : "b-ok") %>'><%# Eval("StockQty") %></span></td>
                            <td style="white-space:nowrap;">
                                <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-outline btn-sm" CommandName="EditRow" CommandArgument='<%# Eval("VariantId") %>' Text="Sửa" CausesValidation="false" />
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger-outline btn-sm" CommandName="DeleteRow" CommandArgument='<%# Eval("VariantId") %>' Text="Xóa" OnClientClick="return confirm('Ngừng kinh doanh SKU này (bảo toàn lịch sử đơn)?');" CausesValidation="false" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <% if (rptVariants.Items.Count == 0) { %>
                <tr><td colspan="13" class="empty-state">Chưa có biến thể SKU nào phù hợp với bộ lọc hiện tại.</td></tr>
                <% } %>
            </tbody>
        </table>
    </div>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
<script>
(function () {
    function toggle() {
        const collapsed = document.getElementById("entryBody").classList.toggle("collapsed");
        document.getElementById("btnToggleForm").textContent = collapsed ? "▼ Mở form nhập sản phẩm" : "▲ Thu gọn form nhập";
    }
    document.getElementById("btnToggleForm").onclick = toggle;
    document.getElementById("entryHeader").onclick = toggle;

    const fu = document.getElementById("<%= fuImage.ClientID %>");
    const inpUrl = document.getElementById("<%= txtImageUrl.ClientID %>");
    const prev = document.getElementById("imgPreview");
    if (fu) fu.onchange = e => {
        const f = e.target.files[0]; if (!f) return;
        if (f.size > 5 * 1024 * 1024) {
            prev.textContent = "Ảnh vượt quá 5MB";
            if (window.admToast) window.admToast("Dung lượng ảnh tối đa 5MB.");
            fu.value = "";
            return;
        }
        const r = new FileReader();
        r.onload = ev => {
            const img = document.createElement("img");
            img.src = ev.target.result;
            img.alt = "Preview";
            prev.innerHTML = "";
            prev.appendChild(img);
        };
        r.readAsDataURL(f);
    };
    if (inpUrl) inpUrl.oninput = () => {
        const u = (inpUrl.value || "").trim();
        if (!u) { prev.textContent = "Chưa có ảnh"; return; }
        const img = document.createElement("img");
        img.src = u;
        img.alt = "Preview";
        img.onerror = () => { prev.textContent = "URL ảnh không tải được"; };
        prev.innerHTML = "";
        prev.appendChild(img);
    };
})();
</script>
</asp:Content>