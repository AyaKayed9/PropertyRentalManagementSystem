
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces
{
    public interface IPropertySubTypeRepository
    {
        Task<List<PropertySubTypeDTO>> GetAllAsync();
        Task<bool> PropertyTypeExistsAsync(int id);
        Task AddAsync(PropertySubType propertySubType);
        Task<PropertySubTypeDTO?> GetByIdAsync(int id);
        Task<PropertySubType?> GetEntityByIdAsync(int id);
        Task UpdateAsync();
        Task DeleteAsync(PropertySubType propertySubType);
    }
}
