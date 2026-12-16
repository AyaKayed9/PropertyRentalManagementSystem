using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Properties
{
    public interface IPropertyRepository
    {
        Task<List<PropertyDto>> GetAllAsync();
        Task<List<PropertyDto>> GetAllArchivedAsync();
        Task<PropertyDto?> GetByIdAsync(int propertyId);
        Task<PropertyDto?> GetArchivedByIdAsync(int propertyId);
        Task AddAsync(Property property);
        Task<bool> PropertyTypeExistsAsync(int propertyTypeId);
        Task<Property?> GetActiveEntityByIdAsync(int propertyId);
        Task<Property?> GetArchivedEntityByIdAsync(int propertyId);
        Task UpdateAsync();      
    }
}
