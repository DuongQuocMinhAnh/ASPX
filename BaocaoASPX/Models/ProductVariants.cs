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

        public int ProductId { get; set; }

        [Required]
        [StringLength(60)]
        [Index("IX_ProductVariants_SKU", IsUnique = true)]
        public string SKU { get; set; }

        [StringLength(50)]
        public string Capacity { get; set; }

        [StringLength(50)]
        public string ColorName { get; set; }

        [StringLength(20)]
        public string ColorHex { get; set; }

        [StringLength(20)]
        public string TintHex { get; set; }

        [Column(TypeName = "decimal")]
        public decimal CostPrice { get; set; }

        [Column(TypeName = "decimal")]
        public decimal SalePriceInclVat { get; set; }

        public int StockQty { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<InventoryTransactions> InventoryTransactions { get; set; }

        public virtual ICollection<OrderDetails> OrderDetails { get; set; }

        [ForeignKey("ProductId")]
        public virtual Products Products { get; set; }
    }
}
