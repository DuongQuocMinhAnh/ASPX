using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("AuditLogs")]
    public class AuditLogs
    {
        [Key]
        public int LogId { get; set; }

        public int AdminUserId { get; set; }

        [Required]
        [StringLength(60)]
        public string Module { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; }

        [StringLength(1000)]
        public string Detail { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("AdminUserId")]
        public virtual Users Users { get; set; }
    }
}
