namespace PSHP_Membership_Portal.Models.ViewModels
{
    public class PaymentSuccessViewModel
    {
        public string MembershipNumber { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
    }
}
