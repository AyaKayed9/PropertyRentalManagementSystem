
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces
{
    public interface IPropertySubTypeService
    {
        Task<List<PropertySubTypeDto>> GetAllAsync();
        Task<PropertySubTypeDto?> GetByIdAsync(int propertySubTypeId);
        Task<PropertySubTypeDto> CreateAsync(CreatePropertySubTypeDto dto);
        Task<bool> UpdateAsync(int propertySubTypeId, UpdatePropertySubTypeDto dto);
        Task<bool> DeleteAsync(int propertySubTypeId);
    }
}
