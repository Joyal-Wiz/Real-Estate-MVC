using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Real_Estate.ViewModels.Property
{
    public class PropertyViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public string Address { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [Required]
        public decimal RentPerMonth { get; set; }

        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }

        public string PropertyType { get; set; }
        public string Amenities { get; set; }

        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }

        // 🔥 IMAGE
        public List<IFormFile>? ImageFiles { get; set; }
    }
}