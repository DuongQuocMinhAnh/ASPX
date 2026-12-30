using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BaocaoASPX.Models.ViewModels
{
    public class CheckoutViewModel : IValidatableObject
    {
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

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        [RegularExpression(@"^(COD|VietQR)$", ErrorMessage = "Phương thức thanh toán chỉ hỗ trợ COD hoặc VietQR")]
        [Display(Name = "Phương thức thanh toán")]
        public string PaymentMethod { get; set; } = "COD";

        [Display(Name = "Yêu cầu xuất hóa đơn GTGT công ty")]
        public bool RequireVatInvoice { get; set; }

        [StringLength(200, ErrorMessage = "Tên doanh nghiệp không được vượt quá 200 ký tự")]
        [Display(Name = "Tên doanh nghiệp")]
        public string CompanyName { get; set; }

        [StringLength(20, ErrorMessage = "Mã số thuế không được vượt quá 20 ký tự")]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "Mã số thuế phải gồm đúng 10 hoặc 13 chữ số")]
        [Display(Name = "Mã số thuế")]
        public string TaxCode { get; set; }

        [StringLength(150, ErrorMessage = "Email nhận HĐĐT không được vượt quá 150 ký tự")]
        [EmailAddress(ErrorMessage = "Email nhận HĐĐT không đúng định dạng")]
        [Display(Name = "Email nhận HĐĐT")]
        public string InvoiceEmail { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (RequireVatInvoice)
            {
                if (string.IsNullOrWhiteSpace(CompanyName))
                {
                    yield return new ValidationResult(
                        "Vui lòng nhập tên doanh nghiệp để xuất hóa đơn GTGT",
                        new[] { nameof(CompanyName) });
                }

                if (string.IsNullOrWhiteSpace(TaxCode))
                {
                    yield return new ValidationResult(
                        "Vui lòng nhập mã số thuế (10 hoặc 13 chữ số)",
                        new[] { nameof(TaxCode) });
                }
                else if (!Regex.IsMatch(TaxCode.Trim(), @"^\d{10}(\d{3})?$"))
                {
                    yield return new ValidationResult(
                        "Mã số thuế phải gồm đúng 10 hoặc 13 chữ số",
                        new[] { nameof(TaxCode) });
                }

                if (string.IsNullOrWhiteSpace(InvoiceEmail))
                {
                    yield return new ValidationResult(
                        "Vui lòng nhập Email nhận hóa đơn điện tử",
                        new[] { nameof(InvoiceEmail) });
                }
            }
        }
    }
}
