using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.Payment;
using PSHP_Membership_Portal.Models.Payment.Payment;
using System.Runtime;
using System.Transactions;

namespace PSHP_Membership_Portal.Services
{
    public interface IMembershipService
    {
        Task<Member> GetApplicationByIdAsync(string id);
        Task SavePaymentDetailsAsync(string applicationId, string payProId, string orderNumber, decimal amount, string paymentUrl);
        Task<Payments> GetPaymentByPayProIdAsync(string payProId);
        Task<Payments> GetPaymentByApplicationIdAsync(string applicationId);
        Task<decimal> GetPaymentAmountByPayProIdAsync(string payProId);
        Task CompletePaymentAsync(string applicationId,  decimal amountPaid, string paymentMethod, string payProInvoiceId);
        Task UpdatePaymentStatusAsync(string applicationId, PaymentStatus status, string externalStatus);
        Task<(bool Success, decimal Amount)> MarkPaymentAsPaid(string payProInvoiceId);
        Task SendPaymentConfirmationAsync(string applicationId);
        Task<IEnumerable<Payments>> GetPendingPaymentsAsync();
    }
    public class MembershipService : IMembershipService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly PayProSettings _settings;
        private readonly NotificationService _notificationService;

        public MembershipService(ApplicationDbContext context,IEmailService emailService, IOptions<PayProSettings> settings, NotificationService notificationService)
        {
            _settings = settings.Value;
            _context = context;
            _emailService = emailService;
            _notificationService = notificationService;
        }
        public async Task<Member> GetApplicationByIdAsync(string id)
        {
            return await _context.Members
                .Include(a => a.Payment)
                .FirstOrDefaultAsync(a => a.UserId == id);
        }
        public async Task SavePaymentDetailsAsync(string applicationId, string payProId, string orderNumber, decimal amount, string paymentUrl)
        {
            var application = await GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                throw new ArgumentException("Application not found");
            }

            var payment = new Payments
            {
                UserId = applicationId,
                PayProId = payProId,
                OrderNumber = orderNumber,
                Amount = amount,
                PaymentUrl = paymentUrl,
                Status ="Pending",
                CreatedDate = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }
        public async Task<Payments> GetPaymentByPayProIdAsync(string payProId)
        {
            return await _context.Payments
                .Include(p => p.Application)
                .FirstOrDefaultAsync(p => p.PayProId == payProId);
        }
        public async Task<decimal> GetPaymentAmountByPayProIdAsync(string payProId)
        {
            try
            {
                var payment = await _context.Payments.FirstOrDefaultAsync(p => p.PayProId == payProId);

                if (payment == null)
                {
                    throw new KeyNotFoundException($"Payment with PayProId {payProId} not found");
                }

                return payment.Amount; // Assuming 'Amount' is a decimal property on Payment
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public async Task<Payments> GetPaymentByApplicationIdAsync(string applicationId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.UserId == applicationId);
        }

        public async Task<(bool Success, decimal Amount)> MarkPaymentAsPaid(string payProInvoiceId)
        {
            try
            {
                var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderNumber != null && p.OrderNumber.ToLower() == payProInvoiceId.ToLower());

                if (payment == null) return (false, 0);
                await CompletePaymentAsync(payment.UserId, payment.Amount,"Debit Card", payProInvoiceId);
                await _notificationService.CreatePaymentNotification(
                payment.UserId,
                payment.Amount,
                "Debit Card");
                return (true, payment.Amount);
            }
            catch(Exception ex)
            {
                return (false,0);
            }
             
        }

        public async Task CompletePaymentAsync(string applicationId, decimal amountPaid, string paymentMethod, string payProInvoiceId)
        {
            var executionStrategy = _context.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteAsync(async () =>
            {
                using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                try
                {
                    var application = await GetApplicationByIdAsync(applicationId);
                    if (application == null)
                    {
                        throw new ArgumentException("Application not found");
                    }

                    var payment = application.Payment;
                    if (payment == null)
                    {
                        throw new ArgumentException("Payment not found");
                    }

                    // Update payment
                    payment.Status = "Completed";
                    payment.AmountPaid = amountPaid;
                    payment.MerchantId = _settings.MerchantId;
                    payment.ReferenceNumber = $"PSHP-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 8)}";
                    payment.MemberId = application.UserId;
                    payment.PaymentDate = DateTime.UtcNow;
                    payment.PaymentMethod = paymentMethod;
                    payment.UpdatedDate = DateTime.UtcNow;
                    payment.CompletedDate = DateTime.UtcNow;
                    payment.InvoiceId = payProInvoiceId;

                    // Update application
                    application.AccountStatus = "Active";
                    application.MembershipStartDate = DateTime.UtcNow;
                    application.MembershipExpiryDate = DateTime.UtcNow.AddYears(1);
                    application.UpdatedDate = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                    scope.Complete();
                   
                }
                catch (Exception ex)
                {
                    throw ;
                }
                
            });
            await SendPaymentConfirmationAsync(applicationId);
        }
        public async Task UpdatePaymentStatusAsync(string applicationId, PaymentStatus status, string externalStatus)
        {
            var application = await GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                throw new ArgumentException("Application not found");
            }

            var payment = application.Payment;
            if (payment == null)
            {
                throw new ArgumentException("Payment not found");
            }

            payment.Status = status.ToString();
            payment.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task SendPaymentConfirmationAsync(string applicationId)
        {
            var application = await GetApplicationByIdAsync(applicationId);
            if (application == null || application.Payment == null)
            {
                return;
            }

            try
            {
                // Send email
                var emailSubject = "PSHP Membership Payment Confirmation";
                var emailBody = $@"
                <h1>Payment Confirmed</h1>
                <p>Your payment for PSHP membership has been successfully processed.</p>
                <p><strong>Membership Number:</strong> {application.UserId}</p>
                <p><strong>Amount Paid:</strong> {application.Payment.AmountPaid.ToString()}</p>
                <p><strong>Payment Date:</strong> {application.Payment.PaymentDate.ToString()}</p>
                <p>Thank you for joining PSHP!</p>";

                await _emailService.SendMailAsync(application.Email, emailSubject, emailBody);

                // Send SMS
                var smsMessage = $"PSHP Payment Confirmed. Membership No: {application.UserId}. Amount: {application.Payment.AmountPaid.ToString()}";
                //await _smsService.SendSmsAsync(application.PhoneNumber, smsMessage);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<Payments>> GetPendingPaymentsAsync()
        {
            return await _context.Payments
                .Where(p => p.Status == PaymentStatus.Pending.ToString() &&
                            p.CreatedDate > DateTime.UtcNow.AddDays(-3)) // Check payments from last 3 days
                .ToListAsync();
        }

    }
}
