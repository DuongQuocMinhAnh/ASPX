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

        [Required(ErrorMessage = "Vui lòng nhập tên thương hiệu")]
        [StringLength(100, ErrorMessage = "Tên thương hiệu không được vượt quá 100 ký tự")]
        [Display(Name = "Thương hiệu")]
        public string BrandName { get; set; }

        [Display(Name = "Hiển thị")]
        public bool IsActive { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
