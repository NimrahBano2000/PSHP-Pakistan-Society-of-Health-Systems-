using Microsoft.AspNetCore.Mvc;

namespace PSHP_Membership_Portal.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
