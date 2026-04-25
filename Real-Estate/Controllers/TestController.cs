using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Real_Estate.Controllers
{
    public class TestController : Controller
    {
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return Content("Admin Access");
        }

        [Authorize(Roles = "Owner")]
        public IActionResult OwnerOnly()
        {
            return Content("Owner Access");
        }

        [Authorize(Roles = "Renter")]
        public IActionResult RenterOnly()
        {
            return Content("Renter Access");
        }

        [Authorize]
        public IActionResult AllLoggedUsers()
        {
            return Content("Any logged-in user");
        }
    }
}