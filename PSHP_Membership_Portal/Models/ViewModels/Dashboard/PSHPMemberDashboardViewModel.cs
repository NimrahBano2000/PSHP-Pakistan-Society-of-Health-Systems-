namespace PSHP_Membership_Portal.Models.ViewModels.Dashboard
{
    public class PSHPMemberDashboardViewModel
    {
        public string MemberId { get; set; }
        public string FullName { get; set; }
        public string MemberCategory { get; set; }
        public string MembershipStatus { get; set; }
        public DateTime? MembershipExpiryDate { get; set; }
        public string? PaymentPlan { get; set; }
      

        public List<NotificationViewModel> Notification { get; set; }
        public List<EventViewModel> UpcomingEvents { get; set; }
       
    }
}
