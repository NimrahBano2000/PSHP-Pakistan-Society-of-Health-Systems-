using Microsoft.EntityFrameworkCore;
using PSHP_Membership_Portal.Models;

namespace PSHP_Membership_Portal.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public NotificationService(ApplicationDbContext context,IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task CreatePaymentNotification(string memberId, decimal amount, string paymentMethod)
        {
            var notification = new Notification
            {
                MemberId = memberId,
                Title = "Payment Received",
                Message = $"Your payment of Rs. {Convert.ToInt32(amount)} via {paymentMethod} has been processed successfully.",
                CreatedDate = DateTime.Now,
                IsRead = false,
                NotificationType = "Payment"
            };

            _context.Notification.Add(notification);
            await _context.SaveChangesAsync();

            // Send email and SMS
            if (int.TryParse(memberId, out int Id))
            {
                var member = await _context.Members.FindAsync(Id);
                if (member != null)
                {
                    await _emailService.SendMailAsync(member.Email, "Payment Confirmation", notification.Message);
                }
            }
        }

        public async Task SendPaymentReminder(string memberId)
        {
            if (int.TryParse(memberId, out int Id))
            {
                var member = await _context.Members.FindAsync(Id);

                if (member == null) return;

                var daysUntilExpiry = (member.MembershipExpiryDate.Value.Date - DateTime.Today).Days; 
                var message = daysUntilExpiry switch
                {
                    <= 0 => "Your membership has expired. Please renew immediately.",
                    <= 30 => $"Your membership expires in {daysUntilExpiry} days. Renew now to avoid interruption.",
                    _ => $"Friendly reminder: Your membership will expire on {member.MembershipExpiryDate:d}. Consider renewing early."
                };

                var notification = new Notification
                {
                    MemberId = memberId,
                    Title = "Membership Reminder",
                    Message = message,
                    CreatedDate = DateTime.Now,
                    IsRead = false,
                    NotificationType = "Reminder"
                };

                _context.Notification.Add(notification);
                await _context.SaveChangesAsync();

                await _emailService.SendMailAsync(member.Email, "Membership Reminder", message);
            }
        }
    }
}
