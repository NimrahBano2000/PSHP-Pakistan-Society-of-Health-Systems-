using Microsoft.EntityFrameworkCore;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.Payment;

namespace PSHP_Membership_Portal.Repository
{
    public interface IPaymentHistoryRepository
    {
        Task<IEnumerable<Payments>> GetUserPaymentHistoryAsync(string userId);
        Task<Payments> GetPaymentDetailsAsync(int paymentId);
        Task<IEnumerable<Payments>> SearchPaymentsAsync(PaymentSearchCriteria criteria);
    }
    public class PaymentHistoryRepository: IPaymentHistoryRepository
    {
        private readonly ApplicationDbContext _context;
        public PaymentHistoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Payments>> GetUserPaymentHistoryAsync(string userId)
        {
            return await _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }
        public async Task<Payments> GetPaymentDetailsAsync(int paymentId)
        {
            return await _context.Payments
                .Include(p => p.Application)
                .FirstOrDefaultAsync(p => p.Id == paymentId);
        }
        public async Task<IEnumerable<Payments>> SearchPaymentsAsync(PaymentSearchCriteria criteria)
        {
            var query = _context.Payments.AsQueryable();

            if (!string.IsNullOrEmpty(criteria.UserId))
                query = query.Where(p => p.UserId == criteria.UserId);

            if (criteria.StartDate.HasValue)
                query = query.Where(p => p.CreatedDate >= criteria.StartDate);

            if (criteria.EndDate.HasValue)
                query = query.Where(p => p.CreatedDate <= criteria.EndDate);

            if (!string.IsNullOrEmpty(criteria.Status))
                query = query.Where(p => p.Status.ToString() == criteria.Status);

            if (!string.IsNullOrEmpty(criteria.SearchTerm))
            {
                query = query.Where(p =>
                    p.OrderNumber.Contains(criteria.SearchTerm) ||
                    p.PayProId.Contains(criteria.SearchTerm));
            }

            return await query
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

    }
    public class PaymentSearchCriteria
    {
        public string UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
        public string SearchTerm { get; set; }
    }
}
