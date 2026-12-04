using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;
using PropertyRentalManagementSystem.Application.Features.Properties.Interfaces;
using PropertyRentalManagementSystem.Domain.Entities;
using PropertyRentalManagementSystem.Infrastructure.Data;


namespace PropertyRentalManagementSystem.Infrastructure.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly PropertyRentalManagementDBContext _context;

        public PropertyRepository(PropertyRentalManagementDBContext context)
        {
            _context = context;
        }
        public Task<List<PropertyDto>> GetAllAsync()
        {
            return _context.Properties
                        .Where(p => p.IsActive)
                        .Select(p => new PropertyDto
                         {
                             PropertyId = p.PropertyId,
                             PropertyTypeId = p.PropertyTypeId,
                             Title = p.Title,
                             Description = p.Description,
                             PropertyStatus = p.PropertyStatus,
                             City = p.City,
                             StreetAddress = p.StreetAddress,
                             AreaSize = p.AreaSize,
                             YearBuilt = p.YearBuilt,
                             IsActive = p.IsActive
                        }).ToListAsync();
        }
        public Task<List<PropertyDto>> GetAllArchivedAsync()
        {
            return _context.Properties
                        .Where(p => !p.IsActive)
                        .Select(p => new PropertyDto
                        {
                            PropertyId = p.PropertyId,
                            PropertyTypeId = p.PropertyTypeId,
                            Title = p.Title,
                            Description = p.Description,
                            PropertyStatus = p.PropertyStatus,
                            City = p.City,
                            StreetAddress = p.StreetAddress,
                            AreaSize = p.AreaSize,
                            YearBuilt = p.YearBuilt,
                            IsActive = p.IsActive
                        }).ToListAsync();
        }
        public Task<PropertyDto?> GetByIdAsync(int propertyId)
        {
            return _context.Properties
                        .Where(p => p.PropertyId == propertyId)
                        .Select(p => new PropertyDto
                        {
                            PropertyId = p.PropertyId,
                            PropertyTypeId = p.PropertyTypeId,
                            Title = p.Title,
                            Description = p.Description,
                            PropertyStatus = p.PropertyStatus,
                            City = p.City,
                            StreetAddress = p.StreetAddress,
                            AreaSize = p.AreaSize,
                            YearBuilt = p.YearBuilt,
                            IsActive = p.IsActive
                        }).FirstOrDefaultAsync();
        }
        public Task<bool> PropertyTypeExistsAsync(int propertyTypeId)
        {
            return _context.PropertyTypes.AnyAsync(pt => pt.PropertyTypeId == propertyTypeId);
        }
        public Task AddAsync(Property property)
        {
            _context.Properties.Add(property);
            return _context.SaveChangesAsync();           
        }
        public Task<Property?> GetEntityByIdAsync(int propertyId)
        {
            return _context.Properties
                           .FirstOrDefaultAsync(p => p.PropertyId == propertyId);
        }
        public async Task UpdateAsync()
        {
            await _context.SaveChangesAsync();           
        }
        public async Task<bool> ActivateAsync(int propertyId)
        {
            return await _context.Properties
                .Where(p => p.PropertyId == propertyId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.IsActive, true)) > 0;
        }
        public async Task<bool> DeactivateAsync(int propertyId)
        {
            return await _context.Properties
                .Where(p => p.PropertyId == propertyId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(p => p.IsActive, false)) > 0;
        }
    }
}
