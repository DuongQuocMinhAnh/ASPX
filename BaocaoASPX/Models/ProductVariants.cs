using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("ProductVariants")]
    public class ProductVariants
    {
        public ProductVariants()
        {
            InventoryTransactions = new HashSet<InventoryTransactions>();
            OrderDetails = new HashSet<OrderDetails>();
        }

        [Key]
        public int VariantId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm gốc")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã SKU")]
        [StringLength(60, ErrorMessage = "Mã SKU không được vượt quá 60 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9\-_]+$", ErrorMessage = "Mã SKU chỉ được chứa chữ, số, dấu gạch ngang (-) hoặc gạch dưới (_)")]
        [Index("IX_ProductVariants_SKU", IsUnique = true)]
        [Display(Name = "Mã SKU")]
        public string SKU { get; set; }

        [StringLength(50, ErrorMessage = "Dung lượng không được vượt quá 50 ký tự")]
        [Display(Name = "Dung lượng / Cấu hình")]
        public string Capacity { get; set; }

        [StringLength(50, ErrorMessage = "Tên màu không được vượt quá 50 ký tự")]
        [Display(Name = "Màu sắc")]
        public string ColorName { get; set; }

        [StringLength(20, ErrorMessage = "Mã màu không được vượt quá 20 ký tự")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu phải đúng định dạng HEX (ví dụ: #C2A388)")]
        [Display(Name = "Mã màu HEX")]
        public string ColorHex { get; set; }

        [StringLength(20, ErrorMessage = "Mã màu nền không được vượt quá 20 ký tự")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu nền phải đúng định dạng HEX (ví dụ: #5E4634)")]
        [Display(Name = "Màu nền HEX")]
        public string TintHex { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Giá vốn không được âm")]
        [Display(Name = "Giá vốn")]
        public decimal CostPrice { get; set; }

        [Column(TypeName = "decimal")]
        [Range(1, 999999999999, ErrorMessage = "Giá bán gồm VAT phải lớn hơn 0")]
        [Display(Name = "Giá bán (gồm VAT)")]
        public decimal SalePriceInclVat { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm")]
        [Display(Name = "Tồn kho")]
        public int StockQty { get; set; }

        [StringLength(500, ErrorMessage = "Đường dẫn ảnh không được vượt quá 500 ký tự")]
        [Display(Name = "Ảnh biến thể")]
        public string ImageUrl { get; set; }

        [Display(Name = "Đang kinh doanh")]
        public bool IsActive { get; set; }

        public virtual ICollection<InventoryTransactions> InventoryTransactions { get; set; }

        public virtual ICollection<OrderDetails> OrderDetails { get; set; }

        [ForeignKey("ProductId")]
        public virtual Products Products { get; set; }
    }
}
