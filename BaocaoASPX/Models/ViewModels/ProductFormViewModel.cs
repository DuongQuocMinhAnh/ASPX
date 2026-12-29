using System.ComponentModel.DataAnnotations;

namespace BaocaoASPX.Models.ViewModels
{
    public class ProductFormViewModel
    {
        public int? ProductId { get; set; }
        public int? VariantId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục sản phẩm")]
        [Range(1, int.MaxValue, ErrorMessage = "Danh mục sản phẩm không hợp lệ")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thương hiệu")]
        [Range(1, int.MaxValue, ErrorMessage = "Thương hiệu không hợp lệ")]
        [Display(Name = "Thương hiệu")]
        public int BrandId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên sản phẩm phải từ 2 đến 200 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã SKU biến thể")]
        [StringLength(60, ErrorMessage = "Mã SKU không được vượt quá 60 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9\-_]+$", ErrorMessage = "Mã SKU chỉ được chứa chữ, số, dấu gạch ngang (-) hoặc gạch dưới (_)")]
        [Display(Name = "Mã SKU")]
        public string SKU { get; set; }

        [StringLength(1000, ErrorMessage = "Mô tả ngắn không được vượt quá 1000 ký tự")]
        [Display(Name = "Mô tả ngắn (Editorial Story)")]
        public string ShortStory { get; set; }

        [StringLength(100, ErrorMessage = "Thông tin bảo hành không được vượt quá 100 ký tự")]
        [Display(Name = "Bảo hành")]
        public string WarrantyText { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập thuế suất VAT")]
        [Range(0, 100, ErrorMessage = "Thuế suất VAT phải từ 0% đến 100%")]
        [Display(Name = "Thuế suất VAT (%)")]
        public decimal VatRate { get; set; } = 10m;

        [StringLength(50, ErrorMessage = "Dung lượng không được vượt quá 50 ký tự")]
        [Display(Name = "Dung lượng / Cấu hình")]
        public string Capacity { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên màu sắc")]
        [StringLength(50, ErrorMessage = "Tên màu sắc không được vượt quá 50 ký tự")]
        [Display(Name = "Tên màu")]
        public string ColorName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã màu HEX")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu phải đúng định dạng HEX (ví dụ: #8B6B4F)")]
        [Display(Name = "Mã màu HEX")]
        public string ColorHex { get; set; } = "#8B6B4F";

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu nền phải đúng định dạng HEX (ví dụ: #5E4634)")]
        [Display(Name = "Màu nền Spotlight (HEX)")]
        public string TintHex { get; set; } = "#5E4634";

        [Required(ErrorMessage = "Vui lòng nhập giá vốn")]
        [Range(0, 999999999999, ErrorMessage = "Giá vốn không được âm")]
        [Display(Name = "Giá vốn")]
        public decimal CostPrice { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán gồm VAT")]
        [Range(1, 999999999999, ErrorMessage = "Giá bán gồm VAT phải lớn hơn 0")]
        [Display(Name = "Giá bán (gồm VAT)")]
        public decimal SalePriceInclVat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng nhập kho")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập kho phải lớn hơn hoặc bằng 1")]
        [Display(Name = "Số lượng nhập kho")]
        public int StockQty { get; set; } = 1;

        [StringLength(500, ErrorMessage = "Đường dẫn ảnh không được vượt quá 500 ký tự")]
        [Display(Name = "URL hình ảnh")]
        public string ImageUrl { get; set; }

        [Display(Name = "Thông số kỹ thuật (JSON)")]
        public string SpecsJson { get; set; }
    }
}
