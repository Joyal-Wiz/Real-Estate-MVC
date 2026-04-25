namespace Real_Estate.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int PropertyListingId { get; set; }
        public PropertyListing PropertyListing { get; set; }

        public int RenterId { get; set; }


        public User Renter { get; set; }

        public DateTime MoveInDate { get; set; }
        public int DurationMonths { get; set; }

        public string Status { get; set; } = "Pending";
    }
}