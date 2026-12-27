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

        [Required]
        [StringLength(120)]
        public string FullName { get; set; }

        [Required]
        [StringLength(150)]
        [Index("IX_Users_Email", IsUnique = true)]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(15)]
        public string Phone { get; set; }

        [Required]
        [StringLength(20)]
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
