using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models.Entities
{
    [Table("ThuongHieu")]
    public class ThuongHieu
    {
        [Key]
        public int MaThuongHieu { get; set; }

        [Required(ErrorMessage = "Tên thương hiệu không được để trống")]
        [StringLength(100)]
        [Display(Name = "Tên thương hiệu")]
        public string TenThuongHieu { get; set; }

        [StringLength(100)]
        [Display(Name = "Xuất xứ")]
        public string XuatXu { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
