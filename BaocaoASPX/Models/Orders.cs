using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaocaoASPX.Models
{
    [Table("Orders")]
    public class Orders
    {
        public Orders()
        {
            OrderDetails = new HashSet<OrderDetails>();
        }

        [Key]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Mã đơn hàng không được để trống")]
        [StringLength(40, ErrorMessage = "Mã đơn hàng không được vượt quá 40 ký tự")]
        [Index("IX_Orders_OrderCode", IsUnique = true)]
        [Display(Name = "Mã đơn hàng")]
        public string OrderCode { get; set; }

        [Display(Name = "Ngày tạo đơn")]
        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Họ tên người nhận phải từ 2 đến 120 ký tự")]
        [Display(Name = "Họ tên người nhận")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại VN phải gồm 10 chữ số và bắt đầu bằng 0")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Địa chỉ giao hàng phải từ 5 đến 300 ký tự")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Tổng tiền trước thuế không được âm")]
        [Display(Name = "Tổng trước thuế")]
        public decimal TotalBeforeVat { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Tiền thuế GTGT không được âm")]
        [Display(Name = "Thuế GTGT")]
        public decimal TotalVat { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Số tiền giảm giá không được âm")]
        [Display(Name = "Giảm giá")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal")]
        [Range(0, 999999999999, ErrorMessage = "Tổng thanh toán không được âm")]
        [Display(Name = "Tổng thanh toán")]
        public decimal GrandTotal { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        [StringLength(30)]
        [Display(Name = "Phương thức thanh toán")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Trạng thái đơn hàng không được để trống")]
        [StringLength(40)]
        [Display(Name = "Trạng thái đơn hàng")]
        public string OrderStatus { get; set; }

        [Required(ErrorMessage = "Trạng thái thanh toán không được để trống")]
        [StringLength(40)]
        [Display(Name = "Trạng thái thanh toán")]
        public string PaymentStatus { get; set; }

        [Display(Name = "Yêu cầu xuất hóa đơn GTGT")]
        public bool RequireVatInvoice { get; set; }

        [StringLength(20, ErrorMessage = "Mã số thuế không được vượt quá 20 ký tự")]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "Mã số thuế phải gồm đúng 10 hoặc 13 chữ số")]
        [Display(Name = "Mã số thuế")]
        public string TaxCode { get; set; }

        [StringLength(200, ErrorMessage = "Tên doanh nghiệp không được vượt quá 200 ký tự")]
        [Display(Name = "Tên doanh nghiệp")]
        public string CompanyName { get; set; }

        [StringLength(150, ErrorMessage = "Email nhận HĐĐT không được vượt quá 150 ký tự")]
        [EmailAddress(ErrorMessage = "Email nhận HĐĐT không đúng định dạng")]
        [Display(Name = "Email nhận HĐĐT")]
        public string InvoiceEmail { get; set; }

        [StringLength(60, ErrorMessage = "Số hóa đơn không được vượt quá 60 ký tự")]
        [Display(Name = "Số hóa đơn điện tử")]
        public string InvoiceNo { get; set; }

        public virtual ICollection<OrderDetails> OrderDetails { get; set; }

        [ForeignKey("UserId")]
        public virtual Users Users { get; set; }
    }
}
