using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Properties.Interfaces
{
    public interface IPropertyService
    {
        Task<List<PropertyDto>> GetAllAsync();
        Task<List<PropertyDto>> GetAllArchivedAsync();
        Task<PropertyDto?> GetByIdAsync(int propertyId);
        Task<PropertyDto> CreateAsync(CreatePropertyDto dto);
        Task<bool> UpdateAsync(int propertyId, UpdatePropertyDto dto);
        Task<bool> DeactivateAsync(int propertyId);
        Task<bool> ActivateAsync(int propertyId);
    }
}
