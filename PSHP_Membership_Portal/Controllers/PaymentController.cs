using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.Payment;
using PSHP_Membership_Portal.Models.Payment.Payment;
using PSHP_Membership_Portal.Models.ViewModels;
using PSHP_Membership_Portal.Services;
using System.Security.Claims;

namespace PSHP_Membership_Portal.Controllers
{
    [Route("[controller]")]
    public class PaymentController : Controller
    {
        private readonly IPayProService _payProService;
        private readonly IMembershipService _membershipService;
        private readonly PayProSettings _payProSettings;
        private readonly ApplicationDbContext _db;

        public PaymentController(IPayProService payProService,IMembershipService membershipService,ApplicationDbContext db, IOptions<PayProSettings> payProSettings)
        {
            _payProService = payProService;
            _membershipService = membershipService;
            _payProSettings = payProSettings.Value;
            _db = db;
        }

        [HttpGet("initiate/{membershipApplicationId}")]
        public async Task<IActionResult> Initiate(string membershipApplicationId)
        {
            var application = await _membershipService.GetApplicationByIdAsync(membershipApplicationId);
            if (application == null)
            {
                return NotFound();
            }

            return View(new InitiatePaymentViewModel
            {
                ApplicationId = application.UserId,
                FullName = application.Name,
                MembershipFee = application.MembershipFee
            });
        }


        //[HttpGet]
        //public IActionResult Initiate()
        //{
        //    var model = new PaymentViewModel();
        //    return View(model);
        //}

        [HttpPost("InitiatePayment")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InitiatePayment([FromForm]  string applicationId)
        {
            var application = await _membershipService.GetApplicationByIdAsync(applicationId);

            if (application == null )
            {
                return NotFound();
            }


            var returnUrl = Url.Action("Return", "Payment", new { applicationId = application.Id }, Request.Scheme);

            var orderRequest = new PayProOrderRequest
            {
                OrderNumber = $"PSHP-{application.Id}-{DateTime.Now:yyyyMMddHHmmss}",
                OrderAmount = application.MembershipFee,
                OrderDueDate = DateTime.Now.AddDays(10).ToString("dd/MM/yyyy"),
                OrderType = "Service",
                IssueDate = DateTime.Now.ToString("dd/MM/yyyy"),
                OrderExpireAfterSeconds = 0,
                CustomerName = application.Name,
                CustomerMobile = application.Phone,
                CustomerEmail = application.Email,
                CustomerAddress = "",
                Ecommerce_return_url = returnUrl
            };
            // Prepare the callback URL with required parameters
            var callbackUrl = Url.Action("Callback", "PaymentApi", new
            {
                username = _payProSettings.Username,
                password = _payProSettings.Password,
                csvinvoicoids = orderRequest.OrderNumber
            }, Request.Scheme);
            try
            {

                var response = await _payProService.CreatePaymentOrderAsync(orderRequest);

                await _membershipService.SavePaymentDetailsAsync(
                    application.UserId,
                    response.PayProId,
                    response.OrderNumber,
                    Convert.ToDecimal(response.OrderAmount),
                    response.Click2Pay);

                // Append the callback URL to the Click2Pay URL for card payments
                var paymentUrl = $"{response.Click2Pay}&callback_url={Uri.EscapeDataString(callbackUrl)}";
                return Redirect(paymentUrl);
            }
            catch (Exception ex)
            {
                return View("Error", new ErrorViewModel
                {
                    RequestId = "Failed to initiate payment. Please try again later.",
                    Details = ex.Message
                });
            }
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Initiate(PaymentViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (int.TryParse(userId, out int memberId))
        //    {
        //        var member = await _db.Members.FindAsync(memberId);

        //        if (member == null)
        //        {
        //            return NotFound();
        //        }

        //        var paymentRequest = new PayProPaymentRequest
        //        {
        //            Amount = model.Amount,
        //            Description = "PSHP Membership Fee",
        //            ReferenceNumber = $"PSHP-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 8)}",
        //            CustomerName = member.Name,
        //            CustomerEmail = member.Email,
        //            CustomerPhone = member.Phone
        //        };

        //        var response = await _payProService.CreatePayment(paymentRequest);

        //        if (response.Success)
        //        {
        //            // Save payment record
        //            var pay = new Payments
        //            {
        //                MemberId = userId,
        //                Amount = model.Amount,
        //                TransactionId = response.TransactionId,
        //                InvoiceId = response.InvoiceId,
        //                Status = "Pending",
        //                CreatedDate = DateTime.Now,
        //                ReferenceNumber = paymentRequest.ReferenceNumber
        //            };

        //            _db.Payments.Add(pay);
        //            await _db.SaveChangesAsync();

        //            return Redirect(response.PaymentUrl);
        //        }

        //        ModelState.AddModelError("", response.ErrorMessage ?? "Payment initiation failed");
        //        return View(model);
        //    }
        //    return View(model);
        //}

        //[HttpGet]
        //public async Task<IActionResult> Confirm(string transaction_id)
        //{
        //    var payment = await _db.Payments
        //        .FirstOrDefaultAsync(p => p.TransactionId == transaction_id);

        //    if (payment == null)
        //    {
        //        return NotFound();
        //    }

        //    // Verify payment with PayPro API
        //    // Update payment status to Completed
        //    payment.Status = "Completed";
        //    payment.CompletedDate = DateTime.Now;

        //    // Update member status
        //    var member = await _db.Members.FindAsync(payment.MemberId);
        //    member.AccountStatus = "Active";
        //    member.MembershipExpiryDate = DateTime.Now.AddYears(1);

        //    await _db.SaveChangesAsync();

        //    return View("PaymentSuccess");
        //}
        [HttpGet]
        public IActionResult Cancel(string transaction_id)
        {
            // Optional: Update payment status to Cancelled
            return View("PaymentCancelled");
        }


        //[HttpGet("payment/return")]
        //public async Task<IActionResult> Return(string applicationId)
        //{


        //    var payment = await _membershipService.GetPaymentByApplicationIdAsync(applicationId);
        //    if (payment == null)
        //    {
        //        return NotFound();
        //    }

        //    if (payment.Status == "00")
        //    {
                

        //        await _membershipService.CompletePaymentAsync(
        //            payment.UserId,
        //            payment.Amount,
        //            "Credit/Debit Card");

        //        return View("Success", new PaymentSuccessViewModel
        //        {
        //            MembershipNumber = payment.UserId,
        //            PaymentAmount = payment.Amount,
        //            PaymentDate = DateTime.UtcNow,
        //            PaymentMethod = "Credit/Debit Card"
        //        });
        //    }

        //    // For other payment methods, check status via API
        //    try
        //    {
        //        var statusResponse = await _payProService.CheckPaymentStatusAsync(payment.PayProId);
        //        if (statusResponse.IsPaid)
        //        {
        //            var membershipNumber = $"PSHP-{DateTime.Now:yyyyMM}-{payment.UserId}";

        //            await _membershipService.CompletePaymentAsync(
        //                payment.UserId,
        //                statusResponse.AmountPaid,
        //                statusResponse.PaymentMethod);

        //            return View("Success", new PaymentSuccessViewModel
        //            {
        //                MembershipNumber = membershipNumber,
        //                PaymentAmount = statusResponse.AmountPaid,
        //                PaymentDate = statusResponse.PaymentDate,
        //                PaymentMethod = statusResponse.PaymentMethod
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return View("Pending", new PaymentPendingViewModel
        //    {
        //        PaymentId = payment.PayProId,
        //        OrderNumber = payment.OrderNumber
        //    });
        //}


        [HttpGet("status/{payProId}")]
        public async Task<IActionResult> CheckStatus(string payProId)
        {
            try
            {
                var status = await _payProService.CheckPaymentStatusAsync(payProId);
                return Ok(status);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
