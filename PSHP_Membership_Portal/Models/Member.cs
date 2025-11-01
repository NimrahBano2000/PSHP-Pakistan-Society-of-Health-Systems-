
using PSHP_Membership_Portal.Models.Payment;
using PSHP_Membership_Portal.ValidationAttributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSHP_Membership_Portal.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string? TemporaryPassword { get; set; }
        [Required]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        [Range(18, 99, ErrorMessage = "Age must be between 18 and 99")]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Member Status")]
        public string Status { get; set; } // Pharmacist or Student

        // For pharmacists only
        // Conditional validation for Pharmacist fields
        [Display(Name = "Employment Status")]
        [RequiredIf("Status", "Pharmacist", ErrorMessage = "Employment status is required for pharmacists")]
        public string? EmploymentStatus { get; set; }

        [Display(Name = "Pharmacy Sector")]
        [RequiredIf("Status", "Pharmacist", ErrorMessage = "Pharmacy Sector is required for pharmacists")]
        public string? PharmacySector { get; set; }

        [RequiredIf("Status", "Student", ErrorMessage = "Expected graduation year is required for students")]
        public int? ExpectedGraduationYear { get; set; }


        // New Fields
        [Display(Name = "Current Title")]
        //[RequiredIf("Status", "Pharmacist", ErrorMessage = "Current Title is required for pharmacists")]
        public string? Title { get; set; }

        [Display(Name = "Organization Name")]
        //[RequiredIf("Status", "Pharmacist", ErrorMessage = "Organization Name is required for pharmacists")]
        public string? Organization { get; set; }

        [Display(Name = "Experiance In Years")]
        //[RequiredIf("Status", "Pharmacist", ErrorMessage = "Experiance In Years is required for pharmacists")]
        public int? ExperianceInYears { get; set; }

        [Display(Name = "Area of Interest")]
        public string? AreaOfInterest { get; set; }

        [Display(Name = "Area of Expertise")]
        public string? AreaOfExpertise { get; set; }


        [Display(Name = "Receive PSHP Updates")]
        public bool ConsentForUpdates { get; set; }

        public DateTime RegistrationDate { get; set; }
        public DateTime? MembershipStartDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? MembershipExpiryDate { get; set; }
        public string? PaymentPlan { get; set; }
        public string AccountStatus { get; set; } = "Pending";
        
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Membership Fee")]
        public decimal MembershipFee { get; set; }
        public string?  ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordTokenExpiry { get; set; }
        public virtual Payments Payment { get; set; }
    }
}
