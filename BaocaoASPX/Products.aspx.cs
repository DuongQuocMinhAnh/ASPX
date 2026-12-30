using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;

namespace BaocaoASPX
{
    public partial class ProductsPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                using (var cat = new CatalogService())
                {
                    ddlCategory.Items.Clear();
                    ddlCategory.Items.Add(new ListItem("Tất cả danh mục", "ALL"));
                    foreach (var c in cat.GetActiveCategories())
                    {
                        ddlCategory.Items.Add(new ListItem(c.Name, c.Slug));
                    }

                    ddlBrand.Items.Clear();
                    ddlBrand.Items.Add(new ListItem("Tất cả hãng", "ALL"));
                    foreach (var b in cat.GetActiveBrands())
                    {
                        ddlBrand.Items.Add(new ListItem(b.BrandName, b.BrandName));
                    }
                }

                string qCat = Request.QueryString["category"];
                if (!string.IsNullOrWhiteSpace(qCat))
                {
                    var item = ddlCategory.Items.FindByValue(qCat) ?? ddlCategory.Items.FindByValue(qCat.ToLowerInvariant());
                    if (item != null) ddlCategory.SelectedValue = item.Value;
                }

                string qBrand = Request.QueryString["brand"];
                if (!string.IsNullOrWhiteSpace(qBrand) && ddlBrand.Items.FindByValue(qBrand) != null)
                {
                    ddlBrand.SelectedValue = qBrand;
                }

                BindProducts();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindProducts();
        }

        private void BindProducts()
        {
            string keyword = Request.QueryString["keyword"];
            using (var cat = new CatalogService())
            {
                var list = cat.GetProducts(ddlCategory.SelectedValue, ddlBrand.SelectedValue, keyword, ddlSort.SelectedValue, 1, 48);
                var rows = list.Select(p =>
                {
                    var first = p.ProductVariants.FirstOrDefault();
                    return new
                    {
                        p.ProductId,
                        p.ProductName,
                        BrandName = p.Brands != null ? p.Brands.BrandName : string.Empty,
                        CategoryName = p.Categories != null ? p.Categories.Name : string.Empty,
                        p.ShortStory,
                        p.VatRate,
                        TintHex = string.IsNullOrWhiteSpace(p.TintHex) ? "#5E4634" : p.TintHex,
                        VariantCount = p.ProductVariants.Count,
                        FirstVariantId = first != null ? first.VariantId : 0,
                        MinPrice = first != null ? first.SalePriceInclVat : 0m
                    };
                }).ToList();

                pnlEmpty.Visible = rows.Count == 0;
                rptProducts.DataSource = rows;
                rptProducts.DataBind();
            }
        }
    }
}
