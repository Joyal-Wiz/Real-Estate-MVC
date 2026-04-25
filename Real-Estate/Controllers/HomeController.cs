using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Real_Estate.Services.Property;

namespace Real_Estate.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPropertyService _service;

        public HomeController(IPropertyService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string? location, decimal? minPrice, decimal? maxPrice, string? type, int? bedrooms)
        {
            var properties = await _service.GetAllActiveProperties();

            if (!string.IsNullOrEmpty(location))
            {
                var keyword = location.ToLower();

                properties = properties.Where(p =>
                    (!string.IsNullOrEmpty(p.Address) && p.Address.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(p.Title) && p.Title.ToLower().Contains(keyword))
                ).ToList();
            }

            if (minPrice.HasValue)
                properties = properties.Where(p => p.RentPerMonth >= minPrice).ToList();

            if (maxPrice.HasValue)
                properties = properties.Where(p => p.RentPerMonth <= maxPrice).ToList();

            if (!string.IsNullOrEmpty(type))
                properties = properties.Where(p => p.PropertyType == type).ToList();

            if (bedrooms.HasValue)
                properties = properties.Where(p => p.Bedrooms == bedrooms).ToList();

            return View(properties);
        }
        public async Task<IActionResult> Details(int id)
        {
            var property = await _service.GetByIdWithImages(id);

            if (property == null || !property.IsApproved)
                return NotFound();

            return View(property);
        }
    }
}