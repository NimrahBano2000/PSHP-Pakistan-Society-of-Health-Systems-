using Microsoft.Extensions.Options;
using PSHP_Membership_Portal.Models.Payment.Payment;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Net.Http;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using PSHP_Membership_Portal.Models.Payment;

namespace PSHP_Membership_Portal.Services
{
    

    public interface IPayProService
    {
        Task<PayProPaymentResponse> CreatePayment(PayProPaymentRequest request);
        Task<PayProOrderResponse> CreatePaymentOrderAsync(PayProOrderRequest orderRequest);
        Task<PaymentStatusResponse> CheckPaymentStatusAsync(string payProId);
    }

    public class PayProService : IPayProService
    {
        private readonly PayProSettings _settings;
        private readonly IHttpClientFactory _httpClientFactory;
        private string _authToken;
        private int _tokenExpiry;
        public PayProService(IOptions<PayProSettings> settings,IHttpClientFactory httpClientFactory)
        {
            _settings = settings.Value;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<PayProOrderResponse> CreatePaymentOrderAsync(PayProOrderRequest orderRequest)
        {
            
            var client = _httpClientFactory.CreateClient();
            var token = await GetAccessToken(client);
            var requestData = new List<object>
        {
            new { MerchantId = _settings.MerchantId },
            new
            {
                OrderNumber = orderRequest.OrderNumber,
                OrderAmount = orderRequest.OrderAmount.ToString("0.00"),
                OrderDueDate = orderRequest.OrderDueDate,
                OrderType = orderRequest.OrderType,
                IssueDate = orderRequest.IssueDate,
                OrderExpireAfterSeconds = orderRequest.OrderExpireAfterSeconds.ToString(),
                CustomerName = orderRequest.CustomerName,
                CustomerMobile = orderRequest.CustomerMobile,
                CustomerEmail = orderRequest.CustomerEmail,
                CustomerAddress = orderRequest.CustomerAddress,
                Ecommerce_return_url = orderRequest.Ecommerce_return_url
            }
        };

            var request = new HttpRequestMessage(HttpMethod.Post, _settings.CreateOrderUrl)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(requestData),
                Encoding.UTF8,
                "application/json")
            };

            request.Headers.Add("Token", token);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            
            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to create payment order. Status: {response.StatusCode}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var responses = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, object>>>(responseContent);

            var status = responses[0]["Status"].ToString();
            if (status != "00")
            {
                throw new Exception($"Payment order creation failed with status: {status}");
            }
            
            var orderDetails = System.Text.Json.JsonSerializer.Serialize(responses[1]);
            try
            {
                var createOrderResponse = System.Text.Json.JsonSerializer.Deserialize<PayProOrderResponse>(orderDetails);
                return createOrderResponse;
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }

        public async Task<PaymentStatusResponse> CheckPaymentStatusAsync(string payProId)
        {
            
            var client = _httpClientFactory.CreateClient();
            var token = await GetAccessToken(client);

            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_settings.OrderStatusUrl}/{payProId}");

            request.Headers.Add("Token", token);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to check payment status. Status: {response.StatusCode}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var statusResponse = System.Text.Json.JsonSerializer.Deserialize<PaymentStatusResponse>(responseContent);

            return statusResponse;
        }
        public async Task<PayProPaymentResponse> CreatePayment(PayProPaymentRequest request)
        {
            var client = _httpClientFactory.CreateClient("PayPro");
            client.BaseAddress = new Uri(_settings.BaseUrl);

            // Get access token first
            var token = await GetAccessToken(client);
            if (string.IsNullOrEmpty(token))
            {
                return new PayProPaymentResponse { Success = false };
            }

            // Prepare payment request
            var paymentRequest = new
            {
                merchant_id = _settings.MerchantId,
                amount = request.Amount,
                currency = "PKR",
                description = request.Description,
                return_url = _settings.ReturnUrl,
                cancel_url = _settings.CancelUrl,
                reference_no = request.ReferenceNumber,
                customer_name = request.CustomerName,
                customer_email = request.CustomerEmail,
                customer_phone = request.CustomerPhone
            };

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsync(
                $"/api/{_settings.ApiVersion}/create_invoice",
                new StringContent(System.Text.Json.JsonSerializer.Serialize(paymentRequest), Encoding.UTF8, "application/json"));

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = System.Text.Json.JsonSerializer.Deserialize<PayProPaymentResponse>(content);
                result.Success = true;
                return result;
            }
            return new PayProPaymentResponse { Success = false };
        }

        private async Task<string> GetAccessToken(HttpClient client)
        {
            if (!string.IsNullOrEmpty(_authToken))
            {
                return _authToken;
            }
            var authUrl = $"{_settings.ApiUrl}/ppro/auth";
            var authRequest = new
            {
                clientid = _settings.ClientId,
                clientsecret = _settings.ClientSecret
            };


            try
            {
                var response = await client.PostAsJsonAsync(authUrl, authRequest);
                response.EnsureSuccessStatusCode();
                if (response.Headers.TryGetValues("Token", out var tokenValues) && response.Headers.TryGetValues("TokenExpiry", out var expiryValues))
                {
                    
                    _authToken = tokenValues.FirstOrDefault();
                    _tokenExpiry = int.Parse(expiryValues.FirstOrDefault() ?? "1440"); // 1 min buffer
                }
                return _authToken;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
    public class PayProTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string Token { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public int TokenExpiry { get; set; }
    }


    public class PayProPaymentRequest
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string ReferenceNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
    }
    public class PayProPaymentResponse
    {
        public bool Success { get; set; }
        public string PaymentUrl { get; set; }
        public string InvoiceId { get; set; }
        public string TransactionId { get; set; }
        public string ErrorMessage { get; set; }
    }
}
