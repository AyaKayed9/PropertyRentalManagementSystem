using PropertyRentalManagementSystem.Application.Common;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Units.Interfaces
{
    public interface IUnitRepository
    {
        Task<PagedResultDto<UnitDto>> GetAllAsync(PaginationParams paginationParams);
        Task<PagedResultDto<UnitDto>> GetAllByPropertyIdAsync(int propertyId, PaginationParams paginationParams);
        Task<Unit?> GetEntityByIdAsync(int unitId);
        Task<bool> IsPropertyActiveAsync(int propertyId);
        Task AddAsync(Unit unit);
        Task<int?> GetPropertyIdByUnitIdAsync(int unitId);
        Task<bool> IsPropertySubTypeValidAsync(int propertyId, int propertySubTypeId);
        Task UpdateAsync();
        Task<UnitDto?> GetByIdAsync(int unitId);
        Task<bool> ActivateAsync(int unitId);
        Task<bool> DeactivateAsync(int unitId);
        Task<bool> IsUnitNumberExistAsync(int unitId, string unitNumber);
        Task<bool> IsUnitNumberExistAsync(int propertyId, int unitId, string unitNumber);
    }
}
