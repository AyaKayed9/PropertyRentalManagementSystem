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

        public async Task<List<PropertySubTypeDTO>> GetAllAsync()
        {
            return await _context.PropertySubTypes
                            .Select(pst => new PropertySubTypeDTO
                            {
                                PropertySubTypeId = pst.PropertySubTypeId,
                                PropertyTypeId = pst.PropertyTypeId,
                                SubTypeName = pst.SubTypeName

                            }).AsNoTracking()
                            .ToListAsync();
        }
        public async Task<bool> PropertyTypeExistsAsync(int id)
        {
            return await _context.PropertyTypes.AnyAsync(pt => pt.PropertyTypeId == id);
        }

        public async Task<PropertySubTypeDTO?> GetByIdAsync(int id)
        {
            return await _context.PropertySubTypes
                          .Where(pst => pst.PropertySubTypeId == id)
                          .Select(p => new PropertySubTypeDTO
                          {
                              SubTypeName = p.SubTypeName,
                              PropertyTypeId = p.PropertyTypeId
                          }).FirstOrDefaultAsync();
        }
        public async Task AddAsync(PropertySubType propertySubType)
        {
            _context.PropertySubTypes.Add(propertySubType);

            await _context.SaveChangesAsync();
        }
        public Task<PropertySubType?> GetEntityByIdAsync(int id)
        {
            return  _context.PropertySubTypes                           
                            .FirstOrDefaultAsync(pst => pst.PropertySubTypeId == id);
        }
        public async Task UpdateAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(PropertySubType propertySubType)
        {
            _context.PropertySubTypes.Remove(propertySubType);
            await _context.SaveChangesAsync();
        }
    }
}
