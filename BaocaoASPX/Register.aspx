<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BaocaoASPX.RegisterPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="lot-page">
        <div class="ed-auth-card">
            <div class="ed-eyebrow" style="text-align:center;">SageTech Member</div>
            <h1 class="lot-title" style="font-size:2.4rem;text-align:center;margin-bottom:20px;">Đăng ký</h1>

            <div class="ed-auth-tabs">
                <a class="ed-auth-tab" href="<%= ResolveUrl("~/Login.aspx") %>">Đăng nhập</a>
                <a class="ed-auth-tab active" href="<%= ResolveUrl("~/Register.aspx") %>">Đăng ký</a>
            </div>

            <asp:Literal ID="litAlert" runat="server" />

            <div class="ed-form-group">
                <label class="ed-label">Họ và tên *</label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="ed-input" MaxLength="120" placeholder="Nguyễn Văn A" />
            </div>
            <div class="ed-form-group">
                <label class="ed-label">Email *</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="ed-input" TextMode="Email" MaxLength="150" placeholder="email@example.com" />
            </div>
            <div class="ed-form-group">
                <label class="ed-label">Số điện thoại (10 số VN)</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="ed-input" MaxLength="15" placeholder="0901234567" />
            </div>
            <div class="ed-form-group">
                <label class="ed-label">Mật khẩu (tối thiểu 6 ký tự) *</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="ed-input" TextMode="Password" />
            </div>
            <div class="ed-form-group">
                <label class="ed-label">Xác nhận mật khẩu *</label>
                <asp:TextBox ID="txtConfirm" runat="server" CssClass="ed-input" TextMode="Password" />
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="Tạo tài khoản →" CssClass="ed-btn-espresso" Style="width:100%;cursor:pointer;" OnClick="btnRegister_Click" />
        </div>
    </section>
</asp:Content>
