using Microsoft.EntityFrameworkCore;
using PSHP_Membership_Portal.Models;

namespace PSHP_Membership_Portal.Services
{
    public class ReminderBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<ReminderBackgroundService> _logger;

        public ReminderBackgroundService(IServiceProvider services,
                                       ILogger<ReminderBackgroundService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _services.CreateScope();
                    var notificationService = scope.ServiceProvider.GetRequiredService<NotificationService>();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    // Get members whose membership expires in 60 days or less
                    var members = await dbContext.Members
                        .Where(m => m.MembershipExpiryDate <= DateTime.Now.AddDays(60))
                        .ToListAsync();

                    foreach (var member in members)
                    {
                        await notificationService.SendPaymentReminder(member.UserId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing reminders");
                }

                // Run daily at 9 AM
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}
