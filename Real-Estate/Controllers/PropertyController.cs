using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Real_Estate.Services.Property;
using Real_Estate.ViewModels.Property;
using Real_Estate.Models;
using System.Security.Claims;

namespace RealEstate.Controllers
{
    [Authorize(Roles = "Owner")]
    public class PropertyController : Controller
    {
        private readonly IPropertyService _service;

        public PropertyController(IPropertyService service)
        {
            _service = service;
        }

        public async Task<IActionResult> MyProperties()
        {
            var userId = GetUserId();

            var properties = await _service.GetOwnerProperties(userId);

            return View(properties);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PropertyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetUserId();

            var property = new PropertyListing
            {
                Title = model.Title,
                Description = model.Description,
                Address = model.Address,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                RentPerMonth = model.RentPerMonth,
                Bedrooms = model.Bedrooms,
                Bathrooms = model.Bathrooms,
                PropertyType = model.PropertyType,
                Amenities = model.Amenities,
                AvailableFrom = model.AvailableFrom,
                AvailableTo = model.AvailableTo,
                OwnerId = userId
            };

            property.Images = new List<PropertyImage>();

            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                foreach (var file in model.ImageFiles)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var path = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    property.Images.Add(new PropertyImage
                    {
                        ImageUrl = "/images/" + fileName
                    });
                }
            }

            await _service.AddProperty(property);

            return RedirectToAction("MyProperties");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetUserId();

            var property = await _service.GetById(id);

            if (property == null || property.OwnerId != userId)
                return Unauthorized();

            var vm = MapToViewModel(property);

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PropertyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetUserId();

            var property = await _service.GetById(model.Id);

            if (property == null || property.OwnerId != userId)
                return Unauthorized();

            property.Title = model.Title;
            property.Description = model.Description;
            property.Address = model.Address;
            property.Latitude = model.Latitude;
            property.Longitude = model.Longitude;
            property.RentPerMonth = model.RentPerMonth;
            property.Bedrooms = model.Bedrooms;
            property.Bathrooms = model.Bathrooms;
            property.PropertyType = model.PropertyType;
            property.Amenities = model.Amenities;
            property.AvailableFrom = model.AvailableFrom;
            property.AvailableTo = model.AvailableTo;

            await _service.UpdateProperty(property);

            return RedirectToAction("MyProperties");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();

            var property = await _service.GetById(id);

            if (property == null || property.OwnerId != userId)
                return Unauthorized();

            await _service.DeleteProperty(property);

            return RedirectToAction("MyProperties");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private PropertyViewModel MapToViewModel(PropertyListing property)
        {
            return new PropertyViewModel
            {
                Id = property.Id,
                Title = property.Title,
                Description = property.Description,
                Address = property.Address,
                Latitude = property.Latitude,
                Longitude = property.Longitude,
                RentPerMonth = property.RentPerMonth,
                Bedrooms = property.Bedrooms,
                Bathrooms = property.Bathrooms,
                PropertyType = property.PropertyType,
                Amenities = property.Amenities,
                AvailableFrom = property.AvailableFrom,
                AvailableTo = property.AvailableTo
            };
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var userId = GetUserId();

            var property = await _service.GetById(id);

            if (property == null || property.OwnerId != userId)
                return Unauthorized();

            property.IsApproved = !property.IsApproved;

            await _service.UpdateProperty(property);

            return RedirectToAction("MyProperties");
        }
    }
}