using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("Categories")]
    public class Categories
    {
        public Categories()
        {
            Products = new HashSet<Products>();
        }

        [Key]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(120)]
        [Index("IX_Categories_Slug", IsUnique = true)]
        public string Slug { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
