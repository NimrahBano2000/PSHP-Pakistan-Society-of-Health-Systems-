using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PSHP_Membership_Portal.Models;
using PSHP_Membership_Portal.Models.Account;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using PSHP_Membership_Portal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using PSHP_Membership_Portal.Services;


namespace PSHP_Membership_Portal.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailService _emailService;
        public AccountController(ApplicationDbContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var member = await _db.Members.Where(m => m.UserId != null && (m.UserId == model.UserId || m.Email == model.UserId)).FirstOrDefaultAsync();
                if (member == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(model);
                }

                if (member != null && VerifyPassword(model.Password, member.Password))
                {
                    await SignInUser(member, model.RememberMe);

                    // Check if password needs to be changed
                    if (model.Password == member.TemporaryPassword)
                    {
                        return RedirectToAction("ChangePassword", new { forceChange = true });
                    }


                    return RedirectToLocal(returnUrl);
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");

            }

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // HttpContext.Session.Clear(); // Remove if not needed
            return RedirectToAction("Login", "Account", new { message = "You have been successfully logged out." });
        }

        [HttpGet]
        public IActionResult ChangePassword(bool forceChange = false)
        {
            return View(new ChangePasswordViewModel { ForceChange = forceChange });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userId, out int memberId))
                {
                    var member = await _db.Members.FindAsync(memberId);


                    if (member == null)
                    {
                        return NotFound();
                    }

                    // Verify old password unless forced change
                    if (!model.ForceChange && !VerifyPassword(model.OldPassword, member.Password))
                    {
                        ModelState.AddModelError("OldPassword", "Incorrect password");
                        return View(model);
                    }

                    // Update password
                    member.Password = HashPassword(model.NewPassword);
                    member.TemporaryPassword = null; // Clear temporary password
                    await _db.SaveChangesAsync();

                    // Refresh auth cookie
                    await HttpContext.SignOutAsync();
                    await SignInUser(member);
                }

                return RedirectToAction("PasswordChangeConfirmation", new
                {
                    forceChange = model.ForceChange
                });
            }

            return View(model);
        }

        private async Task SignInUser(Member member, bool rememberMe = false)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()),
            new Claim(ClaimTypes.Name, member.Name),
            new Claim("UserId", member.UserId),
            new Claim(ClaimTypes.Email, member.Email)
        };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe ? DateTimeOffset.UtcNow.AddDays(30) : null
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Dashboard");
            }
        }

        [HttpGet]
        public IActionResult PasswordChangeConfirmation(bool forceChange = false, string returnUrl = null)
        {
            var model = new ChangePasswordConfirmationViewModel
            {
                ForceChange = forceChange,
                ReturnUrl = returnUrl
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var member = await _db.Members.FirstOrDefaultAsync(m => m.Email == model.Email);
                if (member == null || !(await _db.Members.AnyAsync(m => m.Email == model.Email)))
                {
                    // Don't reveal that the user does not exist
                    return RedirectToAction("ForgotPasswordConfirmation");
                }

                // Generate password reset token
                var token = Guid.NewGuid().ToString();
                member.ResetPasswordToken = token;
                member.ResetPasswordTokenExpiry = DateTime.UtcNow.AddHours(24); // Token valid for 24 hours
                await _db.SaveChangesAsync();

                // Send email
                var resetLink = Url.Action("ResetPassword", "Account",
                    new { email = model.Email, token = token }, Request.Scheme);

                var emailBody = $"Please reset your password by <a href='{resetLink}'>clicking here</a>.";
                await _emailService.SendPasswordChangeEmailAsync(model.Email, "Reset Password", emailBody);

                return RedirectToAction("ForgotPasswordConfirmation");
            }

            return View(model);
        }


        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Invalid password reset token");
            }

            var model = new ResetPasswordViewModel { Email = email, Token = token };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Email == model.Email);
            if (member == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation");
            }

            // Validate token
            if (member.ResetPasswordToken != model.Token ||
                member.ResetPasswordTokenExpiry < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Invalid or expired password reset token");
                return View();
            }

            // Update password
            member.Password = HashPassword(model.Password);
            member.ResetPasswordToken = null;
            member.ResetPasswordTokenExpiry = null;
            await _db.SaveChangesAsync();

            return RedirectToAction("ResetPasswordConfirmation");
        }

        [HttpGet("AccessDenied")]
        public IActionResult AccessDenied(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            // Retrieve any error message passed via TempData
            ViewData["ErrorMessage"] = TempData["ErrorMessage"] ??
                "You don't have permission to access this resource.";

            return View();
        }
        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userId, out int memberId))
            {
                var member = await _db.Members.FindAsync(memberId);

                if (member == null)
                {
                    return NotFound();
                }

                var model = new MemberRegisterViewModel
                {
                    UserId = member.UserId,
                    Name = member.Name,
                    Age = member.Age,
                    Gender = member.Gender,
                    City = member.City,
                    Phone = member.Phone,
                    Email = member.Email,
                    Status = member.Status,
                    EmploymentStatus = member.EmploymentStatus,
                    PharmacySector = member.PharmacySector,
                    ExpectedGraduationYear = member.ExpectedGraduationYear,
                    ConsentForUpdates = member.ConsentForUpdates,
                    Genders = GetGenderOptions(),
                    Statuses = GetStatusOptions(),
                    EmploymentStatuses = GetEmploymentStatusOptions(),
                    PharmacySectors = GetPharmacySectorOptions(),

                    // New Fields
                    AreaOfExpertise = member.AreaOfExpertise ?? "",
                    AreaOfInterest = member.AreaOfInterest ?? "",
                    ExperianceInYears = member.ExperianceInYears ?? 0,
                    Organization = member.Organization ?? "",
                    Title = member.Title ?? "",

                };
                return View(model);
            }
            else
            {
                // handle the case where userId is not a valid integer
                return NotFound(); // or other appropriate response
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(MemberRegisterViewModel model)
        {
            if (model.Status == "Student")
            {
                ModelState.Remove("EmploymentStatus");
                ModelState.Remove("PharmacySector");
                ModelState.Remove("Organization");
                ModelState.Remove("Title");
                ModelState.Remove("ExperianceInYears");
            }
            else if (model.Status == "Pharmacist")
            {
                ModelState.Remove("ExpectedGraduationYear");
            }
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userId, out int memberId))
                {
                    var member = await _db.Members.FindAsync(memberId);

                    if (member == null)
                    {
                        return NotFound();
                    }

                    // Update member properties
                    member.Name = model.Name;
                    member.Age = model.Age;
                    member.Gender = model.Gender;
                    member.City = model.City;
                    member.Phone = model.Phone;
                    member.Email = model.Email;
                    member.Status = model.Status;
                    member.ConsentForUpdates = model.ConsentForUpdates;

                    // New Fields
                    member.AreaOfExpertise = model.AreaOfExpertise;
                    member.AreaOfInterest = model.AreaOfInterest;
                    member.ExperianceInYears = model.ExperianceInYears;
                    member.Organization = model.Status == "Pharmacist" ? model.Organization : null;
                    member.Title = model.Status == "Pharmacist" ?  model.Title : null;

                    // Conditional fields
                    member.EmploymentStatus = model.Status == "Pharmacist" ? model.EmploymentStatus : null;
                    member.PharmacySector = model.Status == "Pharmacist" ? model.PharmacySector : null;
                    member.ExpectedGraduationYear = model.Status == "Student" ? model.ExpectedGraduationYear : null;


                    try
                    {
                        await _db.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Profile updated successfully!";
                        return RedirectToAction(nameof(Profile));
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "An error occurred while updating your profile.");
                    }
                }
                else
                {
                    // handle the case where userId is not a valid integer
                    return NotFound(); // or other appropriate response
                }
            } 

            // If we got here, something went wrong
            // Repopulate dropdowns
            model.Genders = GetGenderOptions();
            model.Statuses = GetStatusOptions();
            model.EmploymentStatuses = GetEmploymentStatusOptions();
            model.PharmacySectors = GetPharmacySectorOptions();

            return View(model);
        }
        private List<SelectListItem> GetGenderOptions()
        {
            return new List<SelectListItem>
    {
        new SelectListItem { Value = "Male", Text = "Male" },
        new SelectListItem { Value = "Female", Text = "Female" },
        new SelectListItem { Value = "Other", Text = "Other" }
    };
        }

        private List<SelectListItem> GetStatusOptions()
        {
            return new List<SelectListItem>
    {
        new SelectListItem { Value = "Pharmacist", Text = "Pharmacist" },
        new SelectListItem { Value = "Student", Text = "Student" }
    };
        }

        private List<SelectListItem> GetEmploymentStatusOptions()
        {
            return new List<SelectListItem>
    {
        new SelectListItem { Value = "Employed", Text = "Employed" },
        new SelectListItem { Value = "Not Employed", Text = "Not Employed" }
    };
        }

        private List<SelectListItem> GetPharmacySectorOptions()
        {
            return new List<SelectListItem>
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
