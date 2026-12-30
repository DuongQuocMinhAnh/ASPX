using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("OrderDetails")]
    public class OrderDetails
    {
        [Key]
        public int OrderDetailId { get; set; }

        public int OrderId { get; set; }

        public int VariantId { get; set; }

        [Required(ErrorMessage = "Mã SKU snapshot không được để trống")]
        [StringLength(60)]
        public string SkuSnapshot { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm snapshot không được để trống")]
        [StringLength(220)]
        public string ProductNameSnapshot { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng sản phẩm phải từ 1 trở lên")]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Đơn giá bán không được âm")]
        public decimal UnitPriceInclVatAtSale { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Giá vốn không được âm")]
        public decimal CostPriceAtSale { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 100, ErrorMessage = "Thuế suất VAT phải từ 0% đến 100%")]
        public decimal VatRateAtSale { get; set; }

        [ForeignKey("OrderId")]
        public virtual Orders Orders { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariants ProductVariants { get; set; }
    }
}
