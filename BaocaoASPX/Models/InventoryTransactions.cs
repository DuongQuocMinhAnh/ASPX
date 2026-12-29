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

        [Required(ErrorMessage = "Loại giao dịch kho không được để trống")]
        [StringLength(30)]
        [Display(Name = "Loại giao dịch")]
        public string Type { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập/xuất phải lớn hơn hoặc bằng 1")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Đơn giá vốn không được âm")]
        [Display(Name = "Đơn giá vốn")]
        public decimal UnitCost { get; set; }

        [StringLength(60, ErrorMessage = "Mã tham chiếu không được vượt quá 60 ký tự")]
        [Display(Name = "Mã tham chiếu")]
        public string ReferenceCode { get; set; }

        [Display(Name = "Thời gian")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariants ProductVariants { get; set; }

        [ForeignKey("CreatedByAdminId")]
        public virtual Users Users { get; set; }
    }
}
