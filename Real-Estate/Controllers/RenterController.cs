using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Real_Estate.Controllers
{
    [Authorize(Roles = "Renter")]
    public class RenterController : Controller
    {
        private readonly IBookingService _bookingService;

        public RenterController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var renterId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            var bookings = await _bookingService.GetRenterBookings(renterId);

            ViewBag.TotalBookings = bookings.Count;
            ViewBag.Pending = bookings.Count(b => b.Status == "Pending");
            ViewBag.Confirmed = bookings.Count(b => b.Status == "Confirmed");

            ViewBag.Name = User.Identity?.Name;

            return View();
        }


        public async Task<IActionResult> MyBookings()
        {
            var renterId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var bookings = await _bookingService.GetRenterBookings(renterId);

            return View(bookings);
        }
    }
}