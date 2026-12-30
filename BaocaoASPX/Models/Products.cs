using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("Products")]
    public class Products
    {
        public Products()
        {
            ProductVariants = new HashSet<ProductVariants>();
        }

        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên sản phẩm phải từ 2 đến 200 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Slug sản phẩm không được để trống")]
        [StringLength(220, ErrorMessage = "Slug không được vượt quá 220 ký tự")]
        [Index("IX_Products_Slug", IsUnique = true)]
        [Display(Name = "Đường dẫn (Slug)")]
        public string Slug { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thương hiệu")]
        [Display(Name = "Thương hiệu")]
        public int BrandId { get; set; }

        [StringLength(1000, ErrorMessage = "Mô tả ngắn không được vượt quá 1000 ký tự")]
        [Display(Name = "Mô tả ngắn")]
        public string ShortStory { get; set; }

        [Display(Name = "Thông số kỹ thuật (JSON)")]
        public string SpecsJson { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 100, ErrorMessage = "Thuế suất VAT phải từ 0% đến 100%")]
        [Display(Name = "Thuế suất VAT (%)")]
        public decimal VatRate { get; set; }

        [StringLength(100, ErrorMessage = "Thông tin bảo hành không được vượt quá 100 ký tự")]
        [Display(Name = "Bảo hành")]
        public string WarrantyText { get; set; }

        [StringLength(20, ErrorMessage = "Mã màu nền không được vượt quá 20 ký tự")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu nền phải đúng định dạng HEX (ví dụ: #5E4634)")]
        [Display(Name = "Màu nền Spotlight (HEX)")]
        public string TintHex { get; set; }

        [StringLength(500, ErrorMessage = "Đường dẫn ảnh không được vượt quá 500 ký tự")]
        [Display(Name = "Ảnh đại diện")]
        public string DefaultImageUrl { get; set; }

        [Display(Name = "Đang kinh doanh")]
        public bool IsActive { get; set; }

        [ForeignKey("BrandId")]
        public virtual Brands Brands { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Categories Categories { get; set; }

        public virtual ICollection<ProductVariants> ProductVariants { get; set; }
    }
}
