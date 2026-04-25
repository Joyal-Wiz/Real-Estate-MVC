namespace Real_Estate.Models
{
    public class PropertyImage
    {
        public int Id { get; set; }

        public string ImageUrl { get; set; }

        public int PropertyListingId { get; set; }
        public PropertyListing PropertyListing { get; set; }
    }
}