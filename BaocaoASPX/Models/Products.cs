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

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; }

        [Required]
        [StringLength(220)]
        [Index("IX_Products_Slug", IsUnique = true)]
        public string Slug { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        [StringLength(1000)]
        public string ShortStory { get; set; }

        public string SpecsJson { get; set; }

        [Column(TypeName = "decimal")]
        public decimal VatRate { get; set; }

        [StringLength(100)]
        public string WarrantyText { get; set; }

        [StringLength(20)]
        public string TintHex { get; set; }

        [StringLength(500)]
        public string DefaultImageUrl { get; set; }

        public bool IsActive { get; set; }

        [ForeignKey("BrandId")]
        public virtual Brands Brands { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Categories Categories { get; set; }

        public virtual ICollection<ProductVariants> ProductVariants { get; set; }
    }
}
