<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BaocaoASPX.LoginPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <div class="ed-auth-card">
            <div class="ed-eyebrow" style="text-align:center;">SageTech Member</div>
            <h1 class="lot-title" style="font-size:2.4rem;text-align:center;margin-bottom:20px;">Đăng nhập</h1>

            <div class="ed-auth-tabs">
                <a class="ed-auth-tab active" href="<%= ResolveUrl("~/Login.aspx") %>">Đăng nhập</a>
                <a class="ed-auth-tab" href="<%= ResolveUrl("~/Register.aspx") %>">Đăng ký</a>
            </div>

            <asp:Literal ID="litAlert" runat="server" />

            <div class="ed-form-group">
                <label class="ed-label" for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="ed-input" TextMode="Email" placeholder="email@example.com" />
            </div>

            <div class="ed-form-group">
                <label class="ed-label" for="<%= txtPassword.ClientID %>">Mật khẩu</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="ed-input" TextMode="Password" placeholder="Nhập mật khẩu" />
            </div>

            <div class="ed-auth-meta">
                <label><asp:CheckBox ID="chkRemember" runat="server" /><span> Ghi nhớ đăng nhập</span></label>
                <span style="color:var(--c-taupe);font-size:0.72rem;">Admin tự về Dashboard</span>
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập →" CssClass="ed-btn-espresso" Style="width:100%;cursor:pointer;" OnClick="btnLogin_Click" />

            <p style="text-align:center;font-size:0.8rem;color:var(--c-taupe);margin:22px 0 0;">
                Chưa có tài khoản? <a href="<%= ResolveUrl("~/Register.aspx") %>" style="color:var(--c-espresso);font-weight:600;">Đăng ký ngay</a>
            </p>
        </div>
    </section>
</asp:Content>
