using System.Collections.Generic;

namespace BaocaoASPX.Models.ViewModels
{
    public class AdminProductsPageViewModel
    {
        public ProductFormViewModel Form { get; set; } = new ProductFormViewModel();
        public bool IsEditing { get; set; }

        // Thông số kỹ thuật chi tiết tách rời để nhập liệu thuận tiện trên Form Admin (lưu vào SpecsJson)
        public string SpecScreen { get; set; }
        public string SpecChip { get; set; }
        public string SpecRam { get; set; }
        public string SpecCamera { get; set; }
        public string SpecBattery { get; set; }
        public string SpecOs { get; set; }
        public string SpecConnectivity { get; set; }

        public string CategoryFilter { get; set; } = "ALL";
        public string Keyword { get; set; }

        public List<Categories> Categories { get; set; } = new List<Categories>();
        public List<Brands> Brands { get; set; } = new List<Brands>();
        public List<AdminProductVariantRowViewModel> Variants { get; set; } = new List<AdminProductVariantRowViewModel>();
    }

    public class AdminProductVariantRowViewModel
    {
        public int VariantId { get; set; }
        public int ProductId { get; set; }
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategorySlug { get; set; }
        public string ShortStory { get; set; }
        public string WarrantyText { get; set; }
        public decimal VatRate { get; set; }
        public string Capacity { get; set; }
        public string ColorName { get; set; }
        public string ColorHex { get; set; }
        public string TintHex { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePriceInclVat { get; set; }
        public int StockQty { get; set; }
        public string ImageUrl { get; set; }

        public string SpecScreen { get; set; }
        public string SpecChip { get; set; }
        public string SpecRam { get; set; }
        public string SpecCamera { get; set; }
        public string SpecBattery { get; set; }
        public string SpecOs { get; set; }
        public string SpecConnectivity { get; set; }

        public string SpecsLine1 { get; set; }
        public string SpecsLine2 { get; set; }
        public string SpecsDetailLine1 { get; set; }
        public string SpecsDetailLine2 { get; set; }
    }
}
