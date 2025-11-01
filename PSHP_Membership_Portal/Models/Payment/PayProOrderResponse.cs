namespace PSHP_Membership_Portal.Models.Payment
{
    public class PayProOrderResponse
    {
        public string Status { get; set; }
        public string PayProId { get; set; }
        public string Click2Pay { get; set; }
        public string short_Click2Pay { get; set; }
        public string BillUrl { get; set; }
        public string short_BillUrl { get; set; }
        public string OrderAmount { get; set; }
        public string OrderNumber { get; set; }
        public string IframeClick2Pay { get; set; }
    }
}
