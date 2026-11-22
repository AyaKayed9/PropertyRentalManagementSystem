
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces
{
    public interface IPropertySubTypeService
    {
        Task<List<PropertySubTypeDTO>> GetAllAsync();
        Task<PropertySubTypeDTO?> GetByIdAsync(int id);
        Task<PropertySubTypeDTO> CreateAsync(CreatePropertySubTypeDTO dto);
        Task<bool> UpdateAsync(int id, UpdatePropertySubTypeDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
