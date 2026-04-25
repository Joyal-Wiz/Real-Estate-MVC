using System.ComponentModel.DataAnnotations;

namespace Real_Estate.Models
{
    public class PropertyListing
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public bool IsFlagged { get; set; } = false;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public decimal RentPerMonth { get; set; }

        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }

        public string PropertyType { get; set; }

        public List<PropertyImage> Images { get; set; } = new List<PropertyImage>();
        public string Amenities { get; set; } 

        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public string? ImageUrl { get; set; }


        public int OwnerId { get; set; }
        public User Owner { get; set; }

        public bool IsApproved { get; set; } = false;
    }
}