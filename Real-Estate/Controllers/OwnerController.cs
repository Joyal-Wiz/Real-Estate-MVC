using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Real_Estate.Services.Property;
using System.Security.Claims;

namespace Real_Estate.Controllers
{
    [Authorize(Roles = "Owner")]
    public class OwnerController : Controller
    {
        private readonly IPropertyService _propertyService;
        private readonly IBookingService _bookingService; 

        public OwnerController(IPropertyService propertyService,
                               IBookingService bookingService)
        {
            _propertyService = propertyService;
            _bookingService = bookingService; 
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var properties = await _propertyService.GetOwnerProperties(userId);

            ViewBag.TotalProperties = properties.Count;
            ViewBag.ActiveProperties = properties.Count(p => p.IsApproved);

            return View();
        }

        public async Task<IActionResult> Bookings()
        {
            var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var bookings = await _bookingService.GetOwnerBookings(ownerId);

            return View(bookings);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _bookingService.UpdateStatus(id, status);
            return RedirectToAction("Bookings");
        }
    }
}