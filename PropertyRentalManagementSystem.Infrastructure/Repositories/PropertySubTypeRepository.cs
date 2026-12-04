using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;
using PropertyRentalManagementSystem.Domain.Entities;
using PropertyRentalManagementSystem.Infrastructure.Data;

namespace PropertyRentalManagementSystem.Infrastructure.Repositories
{
    public class PropertySubTypeRepository : IPropertySubTypeRepository
    {
        private readonly PropertyRentalManagementDBContext _context;
        public PropertySubTypeRepository(PropertyRentalManagementDBContext context)
        {
            _context= context;
        }
        public Task<List<PropertySubTypeDto>> GetAllAsync()
        {
            return _context.PropertySubTypes
                         .Select(pst => new PropertySubTypeDto
                         {
                             PropertySubTypeId = pst.PropertySubTypeId,
                             PropertyTypeId = pst.PropertyTypeId,
                             SubTypeName = pst.SubTypeName
                         
                         }).ToListAsync();
        }
        public Task<bool> PropertyTypeExistsAsync(int propertyTypeId)
        {
            return _context.PropertyTypes.AnyAsync(pt => pt.PropertyTypeId == propertyTypeId);
        }
        public Task<PropertySubTypeDto?> GetByIdAsync(int propertySubTypeId)
        {
            return _context.PropertySubTypes
                          .Where(pst => pst.PropertySubTypeId == propertySubTypeId)
                          .Select(p => new PropertySubTypeDto
                          {
                              PropertySubTypeId = p.PropertySubTypeId,
                              SubTypeName = p.SubTypeName,
                              PropertyTypeId = p.PropertyTypeId
                          }).FirstOrDefaultAsync();
        }
        public Task AddAsync(PropertySubType propertySubType)
        {
            _context.PropertySubTypes.Add(propertySubType);
            return _context.SaveChangesAsync();
        }
        public Task<PropertySubType?> GetEntityByIdAsync(int propertySubTypeId)
        {
            return _context.PropertySubTypes
                            .FirstOrDefaultAsync(pst => pst.PropertySubTypeId == propertySubTypeId);
        }
        public Task UpdateAsync()
        {
            return _context.SaveChangesAsync();
        }
        public Task DeleteAsync(PropertySubType propertySubType)
        {
            _context.PropertySubTypes.Remove(propertySubType);
            return _context.SaveChangesAsync();
        }
        public Task<bool> HasUnitsAsync(int propertySubTypeId)
        {
            return _context.Units.AnyAsync(u => u.PropertySubTypeId == propertySubTypeId);
        }
    }
}
