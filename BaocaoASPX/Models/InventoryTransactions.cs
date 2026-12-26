namespace BaocaoASPX.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class InventoryTransactions
    {
        [Key]
        public int TransId { get; set; }

        public int VariantId { get; set; }

        public int CreatedByAdminId { get; set; }

        [Required]
        [StringLength(30)]
        public string Type { get; set; }

        public int Quantity { get; set; }

        public decimal UnitCost { get; set; }

        [StringLength(60)]
        public string ReferenceCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ProductVariants ProductVariants { get; set; }

        public virtual Users Users { get; set; }
    }
}
