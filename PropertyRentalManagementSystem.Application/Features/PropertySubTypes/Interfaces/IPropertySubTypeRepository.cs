
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces
{
    public interface IPropertySubTypeRepository
    {
        Task<List<PropertySubTypeDto>> GetAllAsync();
        Task<bool> PropertyTypeExistsAsync(int propertySubTypeId);
        Task AddAsync(PropertySubType propertySubType);
        Task<PropertySubTypeDto?> GetByIdAsync(int propertySubTypeId);
        Task<PropertySubType?> GetEntityByIdAsync(int propertySubTypeId);
        Task UpdateAsync();
        Task<bool> HasUnitsAsync(int propertySubTypeId);
        Task DeleteAsync(PropertySubType propertySubType);
    }
}
