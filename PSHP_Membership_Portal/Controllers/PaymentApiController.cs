using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.Payment;
using PSHP_Membership_Portal.Models.Payment.Payment;
using PSHP_Membership_Portal.Models.ViewModels;
using PSHP_Membership_Portal.Services;

namespace PSHP_Membership_Portal.Controllers
{
    [ApiController]
    [Route("PaymentApi")]
    public class PaymentApiController : Controller
    {
        private readonly IPayProService _payProService;
        private readonly IMembershipService _membershipService;

        private readonly PayProSettings _payProSettings;



        public PaymentApiController(IPayProService payProService,IMembershipService membershipService,IOptions<PayProSettings> payProSettings)
        {
            _payProService = payProService;
            _membershipService = membershipService;
            _payProSettings = payProSettings.Value;
        }

       

        [HttpGet("Callback")]
        public async Task<IActionResult> Callback([FromQuery] string username,[FromQuery] string password,[FromQuery] string csvinvoicoids)
        {
            // 1. Validate credentials
            if (username != _payProSettings.Username ||
                password != _payProSettings.Password)
            {
                return BadRequest(new
                {
                    StatusCode = "01",
                    Description = "Invalid credentials"
                });
            }

            // 2. Process each invoice
            var invoiceIds = csvinvoicoids.Split(',');
            var results = new List<object>();

            foreach (var invoiceId in invoiceIds)
            {
                var cleanInvoiceId = invoiceId.Trim();
                try
                {
                    // 3. Update payment status in your system
                    var result = await _membershipService.MarkPaymentAsPaid(cleanInvoiceId);

                    if (result.Success)
                    {

                        if(result.Amount != null)
                        {
                            return View("PaymentSuccess", new PaymentSuccessViewModel
                            {
                                MembershipNumber = username,
                                PaymentAmount = result.Amount,
                                PaymentDate = DateTime.UtcNow,
                                PaymentMethod = "Credit/Debit Card"
                            });
                        }

                    }
                    else
                    {
                        results.Add(new
                        {
                            StatusCode = "03",
                            InvoiceID = cleanInvoiceId,
                            Description = "No records found"
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new
                    {
                        StatusCode = "02",
                        InvoiceID = cleanInvoiceId,
                        Description = "Service failure"
                    });
                }
            }

            // 4. Return response in required format
            return Ok(results);
        }
    }
}
