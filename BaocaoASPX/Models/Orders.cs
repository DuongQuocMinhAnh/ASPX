namespace BaocaoASPX.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Orders
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Orders()
        {
            OrderDetails = new HashSet<OrderDetails>();
        }

        [Key]
        public int OrderId { get; set; }

        [Required]
        [StringLength(40)]
        public string OrderCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(120)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(15)]
        public string Phone { get; set; }

        [Required]
        [StringLength(300)]
        public string Address { get; set; }

        public decimal TotalBeforeVat { get; set; }

        public decimal TotalVat { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal GrandTotal { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentMethod { get; set; }

        [Required]
        [StringLength(40)]
        public string OrderStatus { get; set; }

        [Required]
        [StringLength(40)]
        public string PaymentStatus { get; set; }

        public bool RequireVatInvoice { get; set; }

        [StringLength(20)]
        public string TaxCode { get; set; }

        [StringLength(200)]
        public string CompanyName { get; set; }

        [StringLength(150)]
        public string InvoiceEmail { get; set; }

        [StringLength(60)]
        public string InvoiceNo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetails> OrderDetails { get; set; }

        public virtual Users Users { get; set; }
    }
}
