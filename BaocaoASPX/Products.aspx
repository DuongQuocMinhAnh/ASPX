<%@ Page Title="Sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="BaocaoASPX.ProductsPage" %>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <section class="ed-section" style="padding-top:46px;">
        <div class="ed-section-head ed-reveal">
            <div>
                <div class="ed-eyebrow">Xuân 2027 · The SageTech Collection · Giá đã gồm VAT ✿</div>
                <h2>Tất cả thiết bị</h2>
            </div>
            <div class="ed-filter-row">
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="ed-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                <asp:DropDownList ID="ddlBrand" runat="server" CssClass="ed-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                <asp:DropDownList ID="ddlSort" runat="server" CssClass="ed-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Value="default" Text="Nổi bật" />
                    <asp:ListItem Value="price-asc" Text="Giá tăng dần" />
                    <asp:ListItem Value="price-desc" Text="Giá giảm dần" />
                    <asp:ListItem Value="newest" Text="Mới nhất" />
                </asp:DropDownList>
            </div>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" Style="padding:48px 0;text-align:center;color:var(--c-taupe);">
            Không tìm thấy thiết bị phù hợp với bộ lọc hiện tại.
        </asp:Panel>

        <div class="ed-grid" id="prodGrid">
            <asp:Repeater ID="rptProducts" runat="server">
                <ItemTemplate>
                    <a class='<%# "ed-card ed-reveal is-visible " + (Convert.ToString(Eval("ProductName")).ToLowerInvariant().Contains("iphone") ? "ed-card-featured" : "") %>' href='<%# ResolveUrl("~/ProductDetail.aspx?id=" + Eval("ProductId") + "&variantId=" + Eval("FirstVariantId")) %>'>
                        <div class="ed-card-media" style='<%# Convert.ToString(Eval("ProductName")).ToLowerInvariant().Contains("iphone") ? "background:linear-gradient(145deg,#7A1620,#2B070B);" : "background:linear-gradient(145deg,#522420,#26110F);" %>'>
                            <span class="ed-lot-tag"><%# string.Format("Lot {0:00}", Container.ItemIndex + 1) %></span>
                            <asp:Literal ID="litFeaturedBadge" runat="server" Visible='<%# Convert.ToString(Eval("ProductName")).ToLowerInvariant().Contains("iphone") %>' Text="<span class='ed-card-featured-badge'>★ Chủ đề Tết 2027</span>" />
                            <span style="color:#FBF0D9;font-family:var(--font-serif);font-style:italic;font-size:1.55rem;letter-spacing:0.12em;"><%#: Eval("BrandName") %></span>
                            <span class="ed-vat-tag"><%# string.Format("VAT {0:0.##}%", Eval("VatRate")) %></span>
                        </div>
                        <div class="ed-card-meta">
                            <span><%#: Eval("BrandName") %> · <%#: Eval("CategoryName") %></span>
                            <span><%# Eval("VariantCount") %> phiên bản</span>
                        </div>
                        <h3 class="ed-card-title"><%#: Eval("ProductName") %></h3>
                        <p class="ed-card-story"><%#: Eval("ShortStory") %></p>
                        <div class="ed-card-bottom">
                            <span class="ed-card-price"><%# BaocaoASPX.Controllers.Helpers.AuthHelper.FormatVnd(Convert.ToDecimal(Eval("MinPrice"))) %></span>
                            <span class="ed-card-link">Xem chi tiết &rarr;</span>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>
</asp:Content>
