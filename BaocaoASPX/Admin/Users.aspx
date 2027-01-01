<%@ Page Title="Quản lý người dùng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="BaocaoASPX.Admin.UsersPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Quản lý User &amp; Tài khoản</h1>
            <p>Theo dõi tỉ lệ nhận/hủy hàng (cảnh báo đỏ khi ≥ 40%), khóa hoặc xóa mềm tài khoản.</p>
        </div>
        <div class="admin-topbar-actions">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Tìm tên, email, SĐT..." Style="width:220px;max-width:100%;" />
            <asp:Button ID="btnSearch" runat="server" Text="Tìm" CssClass="btn btn-primary btn-sm" OnClick="btnSearch_Click" CausesValidation="false" />
        </div>
    </div>

    <asp:Literal ID="litAlert" runat="server" />

    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>ID</th><th>Họ tên &amp; Email</th><th>SĐT</th><th>Quyền</th>
                    <th>Tỉ lệ nhận hàng</th><th>Tỉ lệ hủy hàng</th><th>Tổng chi tiêu</th><th>Trạng thái</th><th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                    <ItemTemplate>
                        <tr class='<%# Eval("CancelRate") != null && Convert.ToInt32(Eval("CancelRate")) >= 40 ? "row-alert-high" : "" %>'>
                            <td>#<%# Eval("UserId") %></td>
                            <td class="cell-wrap"><strong><%#: Eval("FullName") %></strong><br /><small style="color:var(--muted);"><%#: Eval("Email") %></small></td>
                            <td><%#: Eval("Phone") %></td>
                            <td><span class='<%# "badge " + (BaocaoASPX.Controllers.Helpers.AuthHelper.IsAdminRole(Convert.ToString(Eval("Role"))) ? "b-dark" : "b-brown") %>'><%#: Eval("Role") %></span></td>
                            <td>
                                <%# Eval("DeliveryRate") == null ? "<span style='color:var(--muted);font-size:0.78rem;'>Chưa có đơn</span>" :
                                    string.Format("<div class='rate-box'><div class='rate-top'><span style='color:#2D4025;'>{0}%</span><span style='color:var(--muted);font-size:0.7rem;'>{1}/{2}</span></div><div class='progress-track'><div class='progress-fill' style='width:{0}%;background:var(--c-primary);'></div></div></div>",
                                        Eval("DeliveryRate"), Eval("DeliveredCount"), Convert.ToInt32(Eval("DeliveredCount")) + Convert.ToInt32(Eval("CancelledCount"))) %>
                            </td>
                            <td>
                                <%# Eval("CancelRate") == null ? "—" :
                                    string.Format("<div class='rate-box'><div class='rate-top'><span style='color:{3};'>{0}%</span><span style='color:var(--muted);font-size:0.7rem;'>{1}/{2}</span></div><div class='progress-track'><div class='progress-fill' style='width:{0}%;background:{3};'></div></div></div>",
                                        Eval("CancelRate"), Eval("CancelledCount"), Convert.ToInt32(Eval("DeliveredCount")) + Convert.ToInt32(Eval("CancelledCount")),
                                        Convert.ToInt32(Eval("CancelRate")) >= 40 ? "var(--danger)" : "var(--c-brown)") %>
                            </td>
                            <td><strong style="color:var(--c-brown-dark);"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("TotalSpent"))) %></strong></td>
                            <td><span class='<%# "badge " + (Convert.ToBoolean(Eval("IsActive")) ? "b-ok" : "b-danger") %>'><%# Convert.ToBoolean(Eval("IsActive")) ? "Hoạt động" : "Đã khóa" %></span></td>
                            <td style="white-space:nowrap;">
                                <asp:LinkButton ID="btnLock" runat="server" CssClass="btn btn-outline btn-sm" CommandName="ToggleLock" CommandArgument='<%# Eval("UserId") %>' Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Khóa" : "Mở" %>' CausesValidation="false" />
                                <asp:LinkButton ID="btnDel" runat="server" CssClass="btn btn-danger-outline btn-sm" CommandName="SoftDelete" CommandArgument='<%# Eval("UserId") %>' Text="Xóa" data-user-name='<%#: Eval("FullName") %>' data-user-email='<%#: Eval("Email") %>' data-user-role='<%#: Eval("Role") %>' OnClientClick="return openDeleteUserModal(this);" CausesValidation="false" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <% if (rptUsers.Items.Count == 0) { %>
                <tr><td colspan="9" class="empty-state">Không tìm thấy tài khoản nào phù hợp với từ khóa.</td></tr>
                <% } %>
            </tbody>
        </table>
    </div>

    <div class="modal-backdrop" id="deleteUserModal" role="dialog" aria-modal="true" aria-labelledby="deleteUserModalTitle">
        <div class="modal">
            <h3 class="modal-title danger" id="deleteUserModalTitle">Xác nhận xóa mềm tài khoản</h3>
            <p class="modal-body">
                Hệ thống sẽ đánh dấu <strong>IsDeleted = true</strong> và khóa đăng nhập cho tài khoản bên dưới.
                Toàn bộ lịch sử đơn hàng và số liệu báo cáo doanh thu vẫn được bảo toàn.
                <span class="modal-highlight" id="deleteUserInfo"></span>
            </p>
            <div class="modal-actions">
                <button type="button" class="btn btn-outline btn-sm" onclick="closeDeleteUserModal()">Hủy bỏ</button>
                <button type="button" class="btn btn-danger btn-sm" onclick="confirmDeleteUserModal()">Xác nhận xóa mềm</button>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        (function () {
            var pendingPostback = null;
            var modal = document.getElementById("deleteUserModal");
            var infoEl = document.getElementById("deleteUserInfo");

            window.openDeleteUserModal = function (btn) {
                var href = btn.getAttribute("href") || "";
                var match = href.match(/__doPostBack\('([^']*)','([^']*)'\)/);
                pendingPostback = match ? { target: match[1], arg: match[2] } : null;

                var name = btn.getAttribute("data-user-name") || "";
                var email = btn.getAttribute("data-user-email") || "";
                var role = btn.getAttribute("data-user-role") || "";
                infoEl.textContent = name + " (" + email + ") · Quyền: " + role;
                modal.classList.add("open");
                return false;
            };

            window.closeDeleteUserModal = function () {
                pendingPostback = null;
                modal.classList.remove("open");
            };

            window.confirmDeleteUserModal = function () {
                if (pendingPostback && typeof __doPostBack === "function") {
                    var pb = pendingPostback;
                    pendingPostback = null;
                    modal.classList.remove("open");
                    __doPostBack(pb.target, pb.arg);
                }
            };

            modal.addEventListener("click", function (e) {
                if (e.target === modal) window.closeDeleteUserModal();
            });
            document.addEventListener("keydown", function (e) {
                if (e.key === "Escape" && modal.classList.contains("open")) window.closeDeleteUserModal();
            });
        })();
    </script>
</asp:Content>
