<%@ Page Title="Quản lý người dùng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="BaocaoASPX.Admin.UsersPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-topbar">
        <div>
            <h1>Quản lý User &amp; Tài khoản</h1>
            <p>Theo dõi tỉ lệ nhận/hủy hàng (cảnh báo đỏ khi ≥ 40%), khóa hoặc xóa mềm tài khoản.</p>
        </div>
        <div style="display:flex;gap:8px;align-items:center;">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Tìm tên, email, SĐT..." Style="width:220px;" />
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
                        <tr>
                            <td>#<%# Eval("UserId") %></td>
                            <td><strong><%#: Eval("FullName") %></strong><br /><small style="color:var(--muted);"><%#: Eval("Email") %></small></td>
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
                                <asp:LinkButton ID="btnDel" runat="server" CssClass="btn btn-danger-outline btn-sm" CommandName="SoftDelete" CommandArgument='<%# Eval("UserId") %>' Text="Xóa" OnClientClick="return confirm('Xác nhận xóa mềm (IsDeleted = true) tài khoản này? Dữ liệu đơn hàng & báo cáo vẫn được giữ nguyên.');" CausesValidation="false" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
