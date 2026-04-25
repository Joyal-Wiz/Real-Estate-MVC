using Microsoft.EntityFrameworkCore;
using Real_Estate.Models;
using RealEstate.Data;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;

    public BookingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateBooking(Booking booking)
    {
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Booking>> GetOwnerBookings(int ownerId)
    {
        return await _context.Bookings
            .Include(b => b.PropertyListing)
            .Where(b => b.PropertyListing.OwnerId == ownerId)
            .ToListAsync();
    }

    public async Task UpdateStatus(int bookingId, string status)
    {
        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking != null)
        {
            booking.Status = status;
            await _context.SaveChangesAsync();
        }
    }
    public async Task<List<Booking>> GetRenterBookings(int renterId)
    {
        return await _context.Bookings
            .Include(b => b.PropertyListing)
            .Where(b => b.RenterId == renterId)
            .ToListAsync();
    }
}