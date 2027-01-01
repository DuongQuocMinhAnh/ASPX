using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;

namespace BaocaoASPX.Admin
{
    public partial class ProductsPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                BindVariants();
            }
        }

        private void LoadDropdowns()
        {
            using (var svc = new AdminService())
            {
                var cats = svc.GetCategories();
                ddlCategory.Items.Clear();
                ddlFilterCat.Items.Clear();
                ddlFilterCat.Items.Add(new ListItem("Danh mục: Tất cả", "ALL"));
                foreach (var c in cats)
                {
                    ddlCategory.Items.Add(new ListItem(c.Name, c.CategoryId.ToString()));
                    ddlFilterCat.Items.Add(new ListItem(c.Name, c.Slug));
                }

                var brands = svc.GetBrands();
                ddlBrand.Items.Clear();
                foreach (var b in brands)
                {
                    ddlBrand.Items.Add(new ListItem(b.BrandName, b.BrandId.ToString()));
                }
            }
        }

        private void BindVariants()
        {
            using (var svc = new AdminService())
            {
                var rows = svc.GetProductVariantRows(ddlFilterCat.SelectedValue, txtSearch.Text);
                litCount.Text = rows.Count + " biến thể";
                rptVariants.DataSource = rows;
                rptVariants.DataBind();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindVariants();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var master = Master as AdminMaster;
            int adminId = master != null && master.CurrentAdmin != null ? master.CurrentAdmin.UserId : 0;
            if (adminId <= 0)
            {
                litAlert.Text = "<div class='badge b-danger' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>Phiên đăng nhập quản trị không hợp lệ. Vui lòng đăng nhập lại.</div>";
                return;
            }

            int editId;
            int? editVariantId = int.TryParse(hfEditVariantId.Value, out editId) && editId > 0 ? (int?)editId : null;

            int catId, brandId, stockQty;
            decimal vatRate, costPrice, salePrice;
            int.TryParse(ddlCategory.SelectedValue, out catId);
            int.TryParse(ddlBrand.SelectedValue, out brandId);
            decimal.TryParse(ddlVat.SelectedValue, out vatRate);
            decimal.TryParse(txtCost.Text, out costPrice);
            decimal.TryParse(txtSalePrice.Text, out salePrice);
            int.TryParse(txtStock.Text, out stockQty);

            var specs = new Dictionary<string, string>
            {
                { "Màn hình", txtScreen.Text },
                { "Chip", txtChip.Text },
                { "RAM", txtRam.Text },
                { "Camera", txtCamera.Text },
                { "Pin & Sạc", txtBattery.Text },
                { "Hệ điều hành", txtOs.Text },
                { "Kết nối", txtConn.Text }
            };

            using (var svc = new AdminService())
            {
                var res = svc.SaveProductVariant(
                    adminId,
                    editVariantId,
                    catId,
                    brandId,
                    txtProductName.Text,
                    txtSku.Text,
                    txtStory.Text,
                    txtWarranty.Text,
                    vatRate,
                    txtCapacity.Text,
                    txtColorName.Text,
                    txtColorHex.Text,
                    txtTintHex.Text,
                    costPrice,
                    salePrice,
                    stockQty,
                    txtImageUrl.Text,
                    fuImage.HasFile ? fuImage.PostedFile : null,
                    Server.MapPath("~/Content/images/products"),
                    specs);

                litAlert.Text = string.Format("<div class='badge {0}' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>{1}</div>",
                    res.Success ? "b-ok" : "b-danger", Server.HtmlEncode(res.Message));

                if (res.Success) ResetForm();
                BindVariants();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
            litAlert.Text = string.Empty;
        }

        protected void rptVariants_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int variantId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out variantId)) return;

            if (e.CommandName == "DeleteRow")
            {
                var master = Master as AdminMaster;
                int adminId = master != null && master.CurrentAdmin != null ? master.CurrentAdmin.UserId : 0;
                if (adminId <= 0)
                {
                    litAlert.Text = "<div class='badge b-danger' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>Phiên đăng nhập quản trị không hợp lệ. Vui lòng đăng nhập lại.</div>";
                    return;
                }

                using (var svc = new AdminService())
                {
                    var res = svc.SoftDeleteVariant(adminId, variantId);
                    litAlert.Text = string.Format("<div class='badge {0}' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>{1}</div>",
                        res.Success ? "b-ok" : "b-danger", Server.HtmlEncode(res.Message));
                    BindVariants();
                }
            }
            else if (e.CommandName == "EditRow")
            {
                using (var svc = new AdminService())
                {
                    var row = svc.GetProductVariantRows("ALL", null).FirstOrDefault(x => x.VariantId == variantId);
                    if (row == null) return;

                    hfEditVariantId.Value = row.VariantId.ToString();
                    litFormTitle.Text = "Chỉnh sửa biến thể SKU: " + Server.HtmlEncode(row.SKU);
                    btnSave.Text = "Lưu thay đổi";
                    if (ddlCategory.Items.FindByValue(row.CategoryId.ToString()) != null) ddlCategory.SelectedValue = row.CategoryId.ToString();
                    if (ddlBrand.Items.FindByValue(row.BrandId.ToString()) != null) ddlBrand.SelectedValue = row.BrandId.ToString();
                    txtProductName.Text = row.ProductName;
                    txtSku.Text = row.SKU;
                    txtStory.Text = row.ShortStory;
                    txtWarranty.Text = row.WarrantyText;
                    if (ddlVat.Items.FindByValue(row.VatRate.ToString("0")) != null) ddlVat.SelectedValue = row.VatRate.ToString("0");
                    txtScreen.Text = row.SpecScreen;
                    txtChip.Text = row.SpecChip;
                    txtRam.Text = row.SpecRam;
                    txtCamera.Text = row.SpecCamera;
                    txtBattery.Text = row.SpecBattery;
                    txtOs.Text = row.SpecOs;
                    txtConn.Text = row.SpecConnectivity;
                    txtCapacity.Text = row.Capacity;
                    txtColorName.Text = row.ColorName;
                    txtColorHex.Text = row.ColorHex;
                    txtTintHex.Text = row.TintHex;
                    txtCost.Text = row.CostPrice.ToString("0");
                    txtSalePrice.Text = row.SalePriceInclVat.ToString("0");
                    txtStock.Text = row.StockQty.ToString();
                    txtImageUrl.Text = row.ImageUrl;
                    litImgPreview.Text = !string.IsNullOrWhiteSpace(row.ImageUrl)
                        ? string.Format("<img src=\"{0}\" alt=\"Preview\" onerror=\"this.parentElement.textContent='Chưa có ảnh'\" />", Server.HtmlEncode(ResolveUrl(row.ImageUrl)))
                        : "Chưa có ảnh";
                }
            }
        }

        private void ResetForm()
        {
            hfEditVariantId.Value = string.Empty;
            litFormTitle.Text = "+ Nhập thông tin sản phẩm & biến thể mới";
            btnSave.Text = "+ Lưu & Đẩy lên Storefront";
            txtProductName.Text = string.Empty;
            txtSku.Text = string.Empty;
            txtStory.Text = string.Empty;
            txtWarranty.Text = "12 tháng chính hãng";
            txtScreen.Text = string.Empty;
            txtChip.Text = string.Empty;
            txtRam.Text = string.Empty;
            txtCamera.Text = string.Empty;
            txtBattery.Text = string.Empty;
            txtOs.Text = string.Empty;
            txtConn.Text = string.Empty;
            txtCapacity.Text = string.Empty;
            txtColorName.Text = string.Empty;
            txtColorHex.Text = "#8B6B4F";
            txtTintHex.Text = "#5E4634";
            txtCost.Text = string.Empty;
            txtSalePrice.Text = string.Empty;
            txtStock.Text = "10";
            txtImageUrl.Text = string.Empty;
            litImgPreview.Text = "Chưa có ảnh";
        }
    }
}