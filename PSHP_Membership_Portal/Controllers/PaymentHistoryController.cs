using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.ViewModels;
using PSHP_Membership_Portal.Repository;
using System.Security.Claims;

namespace PSHP_Membership_Portal.Controllers
{
    [Authorize]
    [Route("[controller]")]
    public class PaymentHistoryController : Controller
    {
        private readonly IPaymentHistoryRepository _paymentHistoryRepo;
        private readonly ApplicationDbContext _db;
        public PaymentHistoryController(IPaymentHistoryRepository paymentHistoryRepo,ApplicationDbContext dbContext)
        {
            _paymentHistoryRepo = paymentHistoryRepo;
            _db = dbContext;
        }
        [HttpGet("MyPayments")]
        public async Task<IActionResult> MyPayments(int page = 1, int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userId, out int memberId))
            {

                var member = await _db.Members.FindAsync(memberId);
                var payments = await _paymentHistoryRepo.GetUserPaymentHistoryAsync(member.UserId);



                var pagedPayments = payments
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var model = new PaymentHistoryViewModel
                {
                    Payments = pagedPayments,
                    PagingInfo = new PagingInfo
                    {
                        CurrentPage = page,
                        ItemsPerPage = pageSize,
                        TotalItems = payments.Count()
                    }
                };

                return View(model);
            }
            else
            {
                return View("Error", new ErrorViewModel
                {
                    Details = "Failed to Retrieve Payment history"
                });
            }
            
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var payment = await _paymentHistoryRepo.GetPaymentDetailsAsync(id);

            if (payment == null) return NotFound();

            // Ensure user can only view their own payments
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userId, out int memberId))
            {

                var member = await _db.Members.FindAsync(memberId);
            
                if (payment.UserId != member.UserId && !User.IsInRole("Admin"))
            {
                // Instead of Forbid(), redirect to AccessDenied with a helpful message
                TempData["ErrorMessage"] = "You don't have permission to view this payment record.";
                return RedirectToAction("AccessDenied", "Account", new
                {
                    ReturnUrl = $"/PaymentHistory/Details/{id}"
                });
            }
            }
            return View(new PaymentDetailsViewModel
            {
                Payment = payment,
                Application = payment.Application
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Admin")]
        public async Task<IActionResult> Admin(PaymentSearchCriteria criteria, int page = 1, int pageSize = 20)
        {
            var payments = await _paymentHistoryRepo.SearchPaymentsAsync(criteria);

            var pagedPayments = payments
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new PaymentHistoryViewModel
            {
                Payments = pagedPayments,
                SearchCriteria = criteria,
                PagingInfo = new PagingInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = payments.Count()
                }
            };

            return View(model);
        }

    }
}
