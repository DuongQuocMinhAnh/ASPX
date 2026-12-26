namespace BaocaoASPX.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Products
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Products()
        {
            ProductVariants = new HashSet<ProductVariants>();
        }

        [Key]
        public int ProductId { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; }

        [Required]
        [StringLength(220)]
        public string Slug { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        [StringLength(1000)]
        public string ShortStory { get; set; }

        public string SpecsJson { get; set; }

        public decimal VatRate { get; set; }

        [StringLength(100)]
        public string WarrantyText { get; set; }

        [StringLength(20)]
        public string TintHex { get; set; }

        [StringLength(500)]
        public string DefaultImageUrl { get; set; }

        public bool IsActive { get; set; }

        public virtual Brands Brands { get; set; }

        public virtual Categories Categories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProductVariants> ProductVariants { get; set; }
    }
}
