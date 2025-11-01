using System.ComponentModel.DataAnnotations;

namespace PSHP_Membership_Portal.Models.ViewModels
{
    public class InitiatePaymentViewModel
    {
        [Required]
        public string ApplicationId { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Display(Name = "Membership Fee")]
        //[DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "Rs. {0:N0}", ApplyFormatInEditMode = true)]
        public decimal MembershipFee { get; set; }

        [Display(Name = "Email Address")]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Phone Number")]
        [Phone]
        public string PhoneNumber { get; set; }

        // Additional properties if needed for the view
        [Display(Name = "Payment Methods")]
        public List<string> AvailablePaymentMethods { get; set; } = new List<string>
        {
            "Credit/Debit Card",
            "Bank Transfer",
            "JazzCash",
            "EasyPaisa"
        };

        [Display(Name = "Selected Payment Method")]
        public string SelectedPaymentMethod { get; set; }

        [Display(Name = "Terms and Conditions")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms and conditions")]
        public bool AcceptTerms { get; set; }
    }
}
