namespace PSHP_Membership_Portal.Models.Payment.Payment
{
    public class PayProSettings
    {
        public string BaseUrl { get; set; }
        public string ApiVersion { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string MerchantId { get; set; }
        public string ReturnUrl { get; set; }
        public string CancelUrl { get; set; }
        public string WebhookSecret { get; set; }
        public string CreateOrderUrl { get; set; }
        public string OrderStatusUrl { get; set; }
        public string ApiUrl => $"{BaseUrl}/{ApiVersion}";
    }
}
