using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("Users")]
    public class Users
    {
        public Users()
        {
            AuditLogs = new HashSet<AuditLogs>();
            InventoryTransactions = new HashSet<InventoryTransactions>();
            Orders = new HashSet<Orders>();
        }

        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Họ và tên phải từ 2 đến 120 ký tự")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(150, ErrorMessage = "Email không được vượt quá 150 ký tự")]
        [Index("IX_Users_Email", IsUnique = true)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại VN phải gồm 10 chữ số và bắt đầu bằng 0")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [StringLength(20)]
        [Display(Name = "Vai trò")]
        public string Role { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public virtual ICollection<AuditLogs> AuditLogs { get; set; }

        public virtual ICollection<InventoryTransactions> InventoryTransactions { get; set; }

        public virtual ICollection<Orders> Orders { get; set; }
    }
}
