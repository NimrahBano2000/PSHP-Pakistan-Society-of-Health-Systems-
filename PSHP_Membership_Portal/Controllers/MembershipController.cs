using Microsoft.AspNetCore.Mvc;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.ViewModels;
using PSHP_Membership_Portal.Services;
using Microsoft.AspNetCore.Http;



namespace PSHP_Membership_Portal.Controllers
{
    public class MembershipController : Controller
    {
        private readonly ApplicationDbContext _db; // Use underscore convention for private fields
        private readonly IEmailService _emailService;

        // Constructor injection (DbContext is injected by ASP.NET Core)
        public MembershipController(ApplicationDbContext db, IEmailService emailService)
        {   
            _db = db;
            _emailService = emailService;
        }

        [HttpGet]
        public ActionResult Register()
        {
            var model = new MemberRegisterViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(MemberRegisterViewModel model)
        {
            try
            {
                // Check if email already exists in the database
                if (_db.Members.Any(m => m.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "This email address is already registered.");
                    return View(model);
                }

                string Password = GenerateTemporaryPassword();

                // Clear validation errors for conditional fields
                if (model.Status == "Student")
                {
                    ModelState.Remove("EmploymentStatus");
                    ModelState.Remove("PharmacySector");
                }
                else if (model.Status == "Pharmacist")
                {
                    ModelState.Remove("ExpectedGraduationYear");
                }
                ModelState.Remove("UserId");
                if (ModelState.IsValid)
                {
                    var member = new Member
                    {
                        // REPLACED WITH EMAIL ADDRESS
                        //UserId = GenerateUserId(),
                        UserId = model.Email,
                        Password = HashPassword(Password),
                        TemporaryPassword = Password,
                        Name = model.Name,
                        Age = model.Age,
                        Gender = model.Gender,
                        City = model.City,
                        Phone = model.Phone,
                        Email = model.Email,
                        Status = model.Status,
                        EmploymentStatus = model.Status == "Pharmacist" ? model.EmploymentStatus : null,
                        PharmacySector = model.Status == "Pharmacist" ? model.PharmacySector : null,
                        MembershipFee = model.Status == "Pharmacist" ? 2500 : 1500,
                        ExpectedGraduationYear = model.Status == "Student" ? model.ExpectedGraduationYear : null,
                        ConsentForUpdates = model.ConsentForUpdates,
                        RegistrationDate = DateTime.Now,
                        AccountStatus = "Pending"
                    };

                    _db.Members.Add(member);
                    _db.SaveChanges();

                    // Send email with credentials
                    _emailService.SendLoginCredentialsAsync(
                        member.Email,
                        member.Name,
                        member.UserId,
                        Password,
                        HttpContext);

                    return RedirectToAction("RegistrationSuccess");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Registration failed. Please try again.");
                return View(model);
            }

            // If we got this far, something failed; redisplay form
            return View(model);
        }
        private string GenerateUserId()
        {
            return Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }
        private static string GenerateTemporaryPassword()
        {
            const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
            var random = new Random();
            return new string(Enumerable.Repeat(validChars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        public ActionResult RegistrationSuccess()
        {
            return View();
        }

    }
}
