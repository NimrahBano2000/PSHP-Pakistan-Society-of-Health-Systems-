using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSHP_Membership_Portal.Models.Payment
{
    public class Payments
    {
        [Key] // This attribute marks the property as primary key
        public int Id { get; set; } // Primary key
        public string UserId { get; set; } // Foreign key
        public string PayProId { get; set; }
        [Column("OrderNumber")]
        public string OrderNumber { get; set; }
        public string PaymentUrl { get; set; }
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AmountPaid { get; set; }
        public string? MerchantId { get; set; }
        public string? MemberId { get; set; }
        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        public DateTime? PaymentDate { get; set; }
        public string? TransactionId { get; set; }
        public string? InvoiceId { get; set; }
        public string? ReferenceNumber { get; set; }
        public string Status { get; set; } // Pending, Completed, Failed, Cancelled
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        //public string? TransactionDetails { get; set; }

        public Member Application { get; set; }
    }
    public enum PaymentStatus
    {
        [Display(Name = "Pending")]
        Pending,

        [Display(Name = "Completed")]
        Completed,

        [Display(Name = "Failed")]
        Failed,

        [Display(Name = "Refunded")]
        Refunded,

        [Display(Name = "Partially Refunded")]
        PartiallyRefunded,

        [Display(Name = "Cancelled")]
        Cancelled,

        [Display(Name = "Expired")]
        Expired
    }
}
