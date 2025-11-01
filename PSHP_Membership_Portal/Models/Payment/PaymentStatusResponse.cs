namespace PSHP_Membership_Portal.Models.Payment
{
    public class PaymentStatusResponse
    {
        public string Status { get; set; }
        public string OrderNumber { get; set; }
        public string PayProId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsPaid { get; set; }
    }
}
