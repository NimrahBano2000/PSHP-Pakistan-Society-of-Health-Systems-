using System.ComponentModel.DataAnnotations;

namespace PSHP_Membership_Portal.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }
        public string MemberId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; } = false;
    }
}
