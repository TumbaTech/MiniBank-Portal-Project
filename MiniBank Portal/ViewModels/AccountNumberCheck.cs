using System.ComponentModel.DataAnnotations;

namespace MiniBank_Portal.ViewModels;

public class AccountNumberCheck
{
    [Required(ErrorMessage = "Account Number is required.")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "Account Number should be 10 digits.")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Account number must contain digits only.")]
    public string AccountNumber { get; set; }
}
