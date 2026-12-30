using System;
using System.Web.UI;
using BaocaoASPX.Controllers;

namespace BaocaoASPX
{
    public partial class DefaultPage : Page
    {
        public string ProductsJson { get; private set; } = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            var site = Master as SiteMaster;
            if (site != null) site.HeroHeader = true;

            if (Session != null && Session["FlashError"] != null)
            {
                litFlashError.Text = "<div class='st-container' style='margin-top:18px;'><div class='ed-alert ed-alert-error'>" + Server.HtmlEncode(Session["FlashError"].ToString()) + "</div></div>";
                Session.Remove("FlashError");
            }

            using (var cat = new CatalogService())
            {
                rptCatOptions.DataSource = cat.GetActiveCategories();
                rptCatOptions.DataBind();

                rptBrandOptions.DataSource = cat.GetActiveBrands();
                rptBrandOptions.DataBind();

                var products = cat.GetProducts(pageSize: 24);
                ProductsJson = CatalogService.BuildProductsJson(products);
            }
        }
    }
}
