using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using BaocaoASPX.Controllers;

namespace BaocaoASPX
{
    public partial class ProductDetailPage : Page
    {
        public int ProductId { get; private set; }
        public string ProductJson { get; private set; } = "null";

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                pnlNotFound.Visible = true;
                pnlDetail.Visible = false;
                return;
            }

            using (var cat = new CatalogService())
            {
                var p = cat.GetProductDetail(id);
                if (p == null)
                {
                    pnlNotFound.Visible = true;
                    pnlDetail.Visible = false;
                    return;
                }

                ProductId = p.ProductId;
                Page.Title = p.ProductName;
                litName.Text = Server.HtmlEncode(p.ProductName);
                litOrigin.Text = Server.HtmlEncode(string.Format("{0} · {1}", p.Brands != null ? p.Brands.BrandName : "", p.Categories != null ? p.Categories.Name : ""));
                litStory.Text = Server.HtmlEncode(p.ShortStory ?? "Thiết bị công nghệ chính hãng tại SageTech.");
                litWarranty.Text = Server.HtmlEncode(p.WarrantyText ?? "12 tháng chính hãng");
                litVatRate.Text = p.VatRate.ToString("0.##");
                litSku.Text = Server.HtmlEncode(p.ProductVariants.First().SKU);

                rptSpecs.DataSource = CatalogService.ParseSpecs(p.SpecsJson);
                rptSpecs.DataBind();

                string arrJson = CatalogService.BuildProductsJson(new List<Models.Products> { p });
                ProductJson = arrJson.Length >= 2 ? arrJson.Substring(1, arrJson.Length - 2) : "null";
            }
        }
    }
}
