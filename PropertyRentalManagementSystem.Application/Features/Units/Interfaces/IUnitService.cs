using PropertyRentalManagementSystem.Application.Common;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Units.Interfaces
{
    public interface IUnitService
    {
        Task<PagedResultDto<UnitDto>> GetAllAsync(PaginationParams paginationParams);
        Task<PagedResultDto<UnitDto>> GetAllByPropertyIdAsync(int propertyId, PaginationParams paginationParams);
        Task<UnitDto> GetByIdAsync(int unitId);
        Task<int?> GetPropertyIdByUnitIdAsync(int unitId);
        Task<UnitDto> CreateAsync(CreateUnitDto dto);        
        Task<bool> UpdateAsync(int unutId, UpdateUnitDto dto);
        Task<bool> ActivateAsync(int unitId);
        Task<bool> DeactivateAsync(int unitId);
    }
}
