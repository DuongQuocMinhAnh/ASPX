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

        [Required]
        [StringLength(60)]
        public string SkuSnapshot { get; set; }

        [Required]
        [StringLength(220)]
        public string ProductNameSnapshot { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal")]
        public decimal UnitPriceInclVatAtSale { get; set; }

        [Column(TypeName = "decimal")]
        public decimal CostPriceAtSale { get; set; }

        [Column(TypeName = "decimal")]
        public decimal VatRateAtSale { get; set; }

        [ForeignKey("OrderId")]
        public virtual Orders Orders { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariants ProductVariants { get; set; }
    }
}
