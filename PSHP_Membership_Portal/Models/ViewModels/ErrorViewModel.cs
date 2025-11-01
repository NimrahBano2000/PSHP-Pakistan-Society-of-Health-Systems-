namespace PSHP_Membership_Portal.Models.ViewModels
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public string? Details { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
