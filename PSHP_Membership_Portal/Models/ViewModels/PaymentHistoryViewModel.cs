using PSHP_Membership_Portal.Models.Payment;
using PSHP_Membership_Portal.Repository;

namespace PSHP_Membership_Portal.Models.ViewModels
{
    public class PaymentHistoryViewModel
    {
        public IEnumerable<Payments> Payments { get; set; }
        public PaymentSearchCriteria SearchCriteria { get; set; }
        public PagingInfo PagingInfo { get; set; }
    }
    public class PaymentDetailsViewModel
    {
        public Payments Payment { get; set; }
        public Member Application { get; set; }
    }

    public class PagingInfo
    {
        public int TotalItems { get; set; }
        public int ItemsPerPage { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / ItemsPerPage);
    }
}
