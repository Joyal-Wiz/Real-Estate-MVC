using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Real_Estate.Models;
using System.Security.Claims;

[Authorize(Roles = "Renter")]
public class BookingController : Controller
{
    private readonly IBookingService _service;

    public BookingController(IBookingService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(int propertyId, DateTime moveInDate, int duration)
    {
        var renterId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var booking = new Booking
        {
            PropertyListingId = propertyId,
            RenterId = renterId,
            MoveInDate = moveInDate,
            DurationMonths = duration
        };

        await _service.CreateBooking(booking);

        return RedirectToAction("Index", "Home");
    }
}