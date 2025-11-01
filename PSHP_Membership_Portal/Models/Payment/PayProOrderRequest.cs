using System.Text.Json.Serialization;

namespace PSHP_Membership_Portal.Models.Payment
{
    public class PayProOrderRequest
    {
        [JsonPropertyName("MerchantId")]
        public string MerchantId { get; set; }

        [JsonPropertyName("OrderNumber")]
        public string OrderNumber { get; set; }

        [JsonPropertyName("OrderAmount")]
        public decimal OrderAmount { get; set; }

        [JsonPropertyName("OrderDueDate")]
        public string OrderDueDate { get; set; }

        [JsonPropertyName("OrderType")]
        public string OrderType { get; set; }

        [JsonPropertyName("IssueDate")]
        public string IssueDate { get; set; }

        [JsonPropertyName("OrderExpireAfterSeconds")]
        public int OrderExpireAfterSeconds { get; set; }

        [JsonPropertyName("CustomerName")]
        public string CustomerName { get; set; }

        [JsonPropertyName("CustomerMobile")]
        public string CustomerMobile { get; set; }

        [JsonPropertyName("CustomerEmail")]
        public string CustomerEmail { get; set; }

        [JsonPropertyName("CustomerAddress")]
        public string CustomerAddress { get; set; }
        public string Ecommerce_return_url { get; set; }
    }
}
