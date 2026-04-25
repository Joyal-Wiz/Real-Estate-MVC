using Real_Estate.Models;

public interface IBookingService
{
    Task CreateBooking(Booking booking);
    Task<List<Booking>> GetOwnerBookings(int ownerId);
    Task UpdateStatus(int bookingId, string status);
    Task<List<Booking>> GetRenterBookings(int renterId);
}