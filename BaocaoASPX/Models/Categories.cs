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

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã slug danh mục")]
        [StringLength(120, ErrorMessage = "Slug danh mục không được vượt quá 120 ký tự")]
        [Index("IX_Categories_Slug", IsUnique = true)]
        [Display(Name = "Slug danh mục")]
        public string Slug { get; set; }

        [Display(Name = "Hiển thị")]
        public bool IsActive { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
