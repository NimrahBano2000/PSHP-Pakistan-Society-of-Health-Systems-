using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.ViewModels.Dashboard;

using System.Security.Claims;
namespace PSHP_Membership_Portal.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            //if (!(_db.Members is IDbAsyncEnumerable<Member>))
            //{
            //    throw new Exception("Async not supported - check EF installation");
            //}
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userId, out int memberId))
            {
                var member = await _db.Members.FindAsync(memberId);

                if (member == null)
                {
                    return NotFound(); 
                }

                // Get notifications (simplified version)
                var notifications = await _db.Notification
                    .Where(n => n.MemberId == member.UserId)
                    .OrderByDescending(n => n.CreatedDate)
                    .Take(3).AsQueryable()  // Explicitly convert to IQueryable
                    .ToListAsync();

                //// Get events (simplified version)
                var upcomingEvents = await _db.Event
                    .Where(e => e.EventDate >= DateTime.Now)
                    .OrderBy(e => e.EventDate)
                    .Take(2)
                    .ToListAsync();



                var viewModel = new PSHPMemberDashboardViewModel
                {
                    MemberId = member.UserId,
                    FullName = $"{member.Name}",
                    MemberCategory = member.Status,
                    MembershipStatus = member.AccountStatus,
                    MembershipExpiryDate = member.MembershipExpiryDate,
                    PaymentPlan = member.PaymentPlan,
                    Notification = notifications.Select(n => new NotificationViewModel
                    {
                        Title = n.Title,
                        Message = n.Message,
                        Date = n.CreatedDate,
                        IsRead = n.IsRead
                    }).ToList(),
                    UpcomingEvents = upcomingEvents.Select(e => new EventViewModel
                    {
                        Title = e.Title,
                        Description = e.Description,
                        Date = e.EventDate,
                        Location = e.Location
                    }).ToList(),

                };

                return View(viewModel);
            }
            else
            {
                // handle the case where userId is not a valid integer
                return NotFound(); // or other appropriate response
            }
        }
    }
}
