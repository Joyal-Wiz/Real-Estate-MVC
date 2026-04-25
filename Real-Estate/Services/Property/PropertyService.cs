using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using Real_Estate.Models;

namespace Real_Estate.Services.Property
{
    public class PropertyService : IPropertyService
    {
        private readonly ApplicationDbContext _context;

        public PropertyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PropertyListing>> GetOwnerProperties(int ownerId)
        {
            return await _context.PropertyListings
                .Include(p => p.Images)
                .Where(p => p.OwnerId == ownerId)
                .ToListAsync();
        }

        public async Task AddProperty(PropertyListing property)
        {
            _context.PropertyListings.Add(property);
            await _context.SaveChangesAsync();
        }
        public async Task<PropertyListing?> GetById(int id)
        {
            return await _context.PropertyListings.FindAsync(id);
        }

        public async Task UpdateProperty(PropertyListing property)
        {
            _context.PropertyListings.Update(property);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteProperty(PropertyListing property)
        {
            _context.PropertyListings.Remove(property);
            await _context.SaveChangesAsync();
        }
        public async Task<List<PropertyListing>> GetAllActiveProperties()
        {
            return await _context.PropertyListings
                .Include(p => p.Images)
                .Where(p => p.IsApproved)
                .ToListAsync();
        }
        public async Task<PropertyListing?> GetByIdWithImages(int id)
        {
            return await _context.PropertyListings
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}