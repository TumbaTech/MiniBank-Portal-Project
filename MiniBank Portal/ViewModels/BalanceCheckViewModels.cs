
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MiniBank_Portal.Models;
namespace MiniBank_Portal.ViewModels
{
    public class BalanceCheckViewModels
    {
        [Required(ErrorMessage = "Account Number is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Account Number should be 10 digits.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Account number must contain digits only.")]
        public string AccountNumber { get; set; }

        //Filled in by the Controller only if the account is found
        public string? CustomerName { get; set; }
        public string? AccountType { get; set; }
        public decimal Balance { get; set; }
        public List<Transaction>? RecentTransactions { get; set;}

        //Filled in by the Controller only if the account is not found
        public string? ErrorMessage { get; set; }




    }


}
