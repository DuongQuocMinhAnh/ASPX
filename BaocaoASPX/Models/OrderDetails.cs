namespace BaocaoASPX.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class OrderDetails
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

        public decimal UnitPriceInclVatAtSale { get; set; }

        public decimal CostPriceAtSale { get; set; }

        public decimal VatRateAtSale { get; set; }

        public virtual Orders Orders { get; set; }

        public virtual ProductVariants ProductVariants { get; set; }
    }
}
