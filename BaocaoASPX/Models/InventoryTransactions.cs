using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("InventoryTransactions")]
    public class InventoryTransactions
    {
        [Key]
        public int TransId { get; set; }

        public int VariantId { get; set; }

        public int CreatedByAdminId { get; set; }

        [Required]
        [StringLength(30)]
        public string Type { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal")]
        public decimal UnitCost { get; set; }

        [StringLength(60)]
        public string ReferenceCode { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariants ProductVariants { get; set; }

        [ForeignKey("CreatedByAdminId")]
        public virtual Users Users { get; set; }
    }
}
