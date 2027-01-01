<%@ Page Title="Quản lý đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="BaocaoASPX.Admin.OrdersPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Lịch sử &amp; Duyệt đơn hàng</h1>
            <p>Tìm theo Tên khách, Mã đơn, Sản phẩm; duyệt đơn, hủy hoàn kho và cấp số HĐĐT.</p>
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
                            <td>
                                <%# Convert.ToBoolean(Eval("RequireVatInvoice"))
                                    ? (string.IsNullOrEmpty(Convert.ToString(Eval("InvoiceNo")))
                                        ? "<span class='badge b-brown'>Chờ xuất HĐ</span>"
                                        : "<span class='badge b-ok'>" + Server.HtmlEncode(Convert.ToString(Eval("InvoiceNo"))) + "</span>")
                                    : "<span class='badge b-brown'>Bán lẻ</span>" %>
                                <asp:PlaceHolder ID="phInvoiceEdit" runat="server" Visible='<%# Convert.ToBoolean(Eval("RequireVatInvoice")) && Convert.ToString(Eval("OrderStatus")) != "Đã hủy" %>'>
                                    <div style="display:flex;gap:4px;align-items:center;margin-top:5px;">
                                        <asp:TextBox ID="txtInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo") %>' MaxLength="60" placeholder="VD: HD-2026-0015" onkeydown="if(event.key==='Enter'){event.preventDefault();var b=this.parentElement.querySelector('a');if(b)b.click();}" Style="width:128px;padding:4px 7px;font-size:0.75rem;border:1px solid var(--border);border-radius:4px;" />
                                        <asp:LinkButton ID="btnSaveInvoice" runat="server" CssClass="btn btn-outline btn-sm" Style="padding:4px 7px;font-size:0.72rem;white-space:nowrap;" CommandName="IssueInvoice" CommandArgument='<%# Eval("OrderId") %>' Text='<%# string.IsNullOrEmpty(Convert.ToString(Eval("InvoiceNo"))) ? "Lưu HĐ" : "Sửa HĐ" %>' CausesValidation="false" />
                                    </div>
                                </asp:PlaceHolder>
                            </td>
                            <td style="white-space:nowrap;">
                                <asp:LinkButton ID="btnShip" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Chờ xác nhận" || Convert.ToString(Eval("OrderStatus")) == "Pending" %>' CssClass="btn btn-primary btn-sm" CommandName="Approve" CommandArgument='<%# Eval("OrderId") %>' Text="Duyệt giao" CausesValidation="false" />
                                <asp:LinkButton ID="btnDone" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Đang giao" || Convert.ToString(Eval("OrderStatus")) == "Chờ xác nhận" || Convert.ToString(Eval("OrderStatus")) == "Pending" %>' CssClass="btn btn-brown btn-sm" CommandName="Complete" CommandArgument='<%# Eval("OrderId") %>' Text="Hoàn tất" CausesValidation="false" />
                                <asp:LinkButton ID="btnCancel" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Chờ xác nhận" || Convert.ToString(Eval("OrderStatus")) == "Pending" || Convert.ToString(Eval("OrderStatus")) == "Đang giao" %>' CssClass="btn btn-danger-outline btn-sm" CommandName="Cancel" CommandArgument='<%# Eval("OrderId") %>' Text="Hủy" data-order-code='<%#: Eval("OrderCode") %>' data-customer-name='<%#: Eval("CustomerName") %>' OnClientClick="return openCancelOrderModal(this);" CausesValidation="false" />
                                <asp:Literal ID="litDone" runat="server" Visible='<%# Convert.ToString(Eval("OrderStatus")) == "Hoàn tất" || Convert.ToString(Eval("OrderStatus")) == "Đã hủy" %>' Text="<span style='color:var(--muted);font-size:0.78rem;'>Đã chốt</span>" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <% if (rptOrders.Items.Count == 0) { %>
                <tr><td colspan="8" class="empty-state">Không có đơn hàng nào khớp với bộ lọc hiện tại.</td></tr>
                <% } %>
            </tbody>
        </table>
    </div>

    <div class="modal-backdrop" id="cancelOrderModal" role="dialog" aria-modal="true" aria-labelledby="cancelOrderModalTitle">
        <div class="modal">
            <h3 class="modal-title danger" id="cancelOrderModalTitle">Xác nhận hủy đơn hàng</h3>
            <p class="modal-body">
                Khi hủy đơn, hệ thống sẽ tự động hoàn lại số lượng tồn kho cho từng biến thể SKU và ghi sổ kho <strong>RETURN</strong> trong Transaction.
                <span class="modal-highlight" id="cancelOrderInfo"></span>
            </p>
            <div class="modal-actions">
                <button type="button" class="btn btn-outline btn-sm" onclick="closeCancelOrderModal()">Quay lại</button>
                <button type="button" class="btn btn-danger btn-sm" onclick="confirmCancelOrderModal()">Xác nhận hủy &amp; hoàn kho</button>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
(function () {
    var pendingPostback = null;
    var modal = document.getElementById("cancelOrderModal");
    var infoEl = document.getElementById("cancelOrderInfo");

    window.openCancelOrderModal = function (btn) {
        var href = btn.getAttribute("href") || "";
        var match = href.match(/__doPostBack\('([^']*)','([^']*)'\)/);
        pendingPostback = match ? { target: match[1], arg: match[2] } : null;

        var code = btn.getAttribute("data-order-code") || "";
        var customer = btn.getAttribute("data-customer-name") || "";
        infoEl.textContent = "Mã đơn: " + code + " · Khách hàng: " + customer;
        modal.classList.add("open");
        return false;
    };

    window.closeCancelOrderModal = function () {
        pendingPostback = null;
        modal.classList.remove("open");
    };

    window.confirmCancelOrderModal = function () {
        if (pendingPostback && typeof __doPostBack === "function") {
            var pb = pendingPostback;
            pendingPostback = null;
            modal.classList.remove("open");
            __doPostBack(pb.target, pb.arg);
        }
    };

    modal.addEventListener("click", function (e) {
        if (e.target === modal) window.closeCancelOrderModal();
    });
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && modal.classList.contains("open")) window.closeCancelOrderModal();
    });
})();
</script>
</asp:Content>