
using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;


namespace PropertyRentalManagementSystem.Application.Features.Properties.Interfaces
{
    public interface IPropertyRepository
    {
        Task<List<PropertyDto>> GetAllAsync();
        Task<List<PropertyDto>> GetAllArchivedAsync();
        Task<PropertyDto?> GetByIdAsync(int propertyId);
        Task AddAsync(Property property);
        Task<bool> PropertyTypeExistsAsync(int propertyTypeId);
        Task<Property?> GetEntityByIdAsync(int propertyId);
        Task UpdateAsync();
        Task<bool> ActivateAsync(int propertyId);
        Task<bool> DeactivateAsync(int propertyId);

    }
}
