using Real_Estate.Models;

namespace Real_Estate.Services.Property
{
    public interface IPropertyService
    {
        Task<List<PropertyListing>> GetOwnerProperties(int ownerId);
        Task AddProperty(PropertyListing property);
        Task<PropertyListing?> GetById(int id);
        Task UpdateProperty(PropertyListing property);
        Task DeleteProperty(PropertyListing property);
        Task<List<PropertyListing>> GetAllActiveProperties();
        Task<PropertyListing?> GetByIdWithImages(int id);
    }
}