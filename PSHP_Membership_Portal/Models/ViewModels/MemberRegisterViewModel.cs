using Microsoft.AspNetCore.Mvc.Rendering;
using PSHP_Membership_Portal.ValidationAttributes;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PSHP_Membership_Portal.Models.ViewModels
{
    public class MemberRegisterViewModel
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }

        [Display(Name = "Employment Status")]
        public string EmploymentStatus { get; set; }

        [Display(Name = "Pharmacy Sector")]
        public string PharmacySector { get; set; }

        [Display(Name = "Expected Graduation Year")]
        public int? ExpectedGraduationYear { get; set; }

        [Display(Name = "I consent to receive updates about CE sessions, webinars, and conferences from PSHP")]
        public bool ConsentForUpdates { get; set; }

        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; }

        // New Fields
        [Display(Name = "Title")]
        public string? Title { get; set; }

        [Display(Name = "Organization")]
        public string? Organization { get; set; }

        [Display(Name = "Experiance In Years")]
        public int? ExperianceInYears { get; set; }

        [Display(Name = "Area Of Interest")]
        public string? AreaOfInterest { get; set; }

        [Display(Name = "Area Of Expertise")]
        public string? AreaOfExpertise { get; set; }


        public string AccountStatus { get; set; } = "Pending";
        // Additional properties for dropdowns
        public List<SelectListItem> Genders { get; set; }
        public List<SelectListItem> Statuses { get; set; }
        public List<SelectListItem> EmploymentStatuses { get; set; }
        public List<SelectListItem> PharmacySectors { get; set; }
        public MemberRegisterViewModel()
        {
            Genders = new List<SelectListItem>
        {
            new SelectListItem { Value = "Male", Text = "Male" },
            new SelectListItem { Value = "Female", Text = "Female" },
            new SelectListItem { Value = "Other", Text = "Other" }
        };

            Statuses = new List<SelectListItem>
        {
            new SelectListItem { Value = "Pharmacist", Text = "Pharmacist" },
            new SelectListItem { Value = "Student", Text = "Student" }
        };

            EmploymentStatuses = new List<SelectListItem>
        {
            new SelectListItem { Value = "Employed", Text = "Employed" },
            new SelectListItem { Value = "Not Employed", Text = "Not Employed" }
        };

            PharmacySectors = new List<SelectListItem>
        {
            new SelectListItem { Value = "Hospital", Text = "Hospital" },
            new SelectListItem { Value = "Retail", Text = "Retail" },
            new SelectListItem { Value = "Pharma Industry", Text = "Pharma Industry" },
            new SelectListItem { Value = "Academia", Text = "Academia" },
            new SelectListItem { Value = "Regulatory", Text = "Regulatory" },
            new SelectListItem { Value = "Other", Text = "Other" }
        };
        }
    }
}
