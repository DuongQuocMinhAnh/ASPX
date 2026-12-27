using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("Brands")]
    public class Brands
    {
        public Brands()
        {
            Products = new HashSet<Products>();
        }

        [Key]
        public int BrandId { get; set; }

        [Required]
        [StringLength(100)]
        public string BrandName { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
