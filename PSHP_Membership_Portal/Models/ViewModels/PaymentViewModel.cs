using System.ComponentModel.DataAnnotations;

namespace PSHP_Membership_Portal.Models.ViewModels
{
    public class PaymentViewModel
    {
        [Required]
        [Range(500, 100000, ErrorMessage = "Amount must be between 500 and 100,000")]
        public decimal Amount { get; set; }

        //[Display(Name = "Payment Method")]
        //public string PaymentMethod { get; set; } // Can be used for payment method selection
    }
}
