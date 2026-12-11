using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Common;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
using PropertyRentalManagementSystem.Application.Features.Units.Interfaces;
using PropertyRentalManagementSystem.Domain.Entities;
using PropertyRentalManagementSystem.Infrastructure.Data;

namespace PropertyRentalManagementSystem.Infrastructure.Repositories
{
    public class UnitRepository : IUnitRepository
    {
        private readonly PropertyRentalManagementDBContext _context;
        public UnitRepository(PropertyRentalManagementDBContext context) 
        {
            _context = context;
        }
        public async Task<PagedResultDto<UnitDto>> GetAllAsync(PaginationParams paginationParams)
        {
            var totalCount = await _context.Units.Where(u => u.IsActive).CountAsync();

            var units = await _context.Units.Where(u => u.IsActive)
                    .OrderBy(u => u.UnitId)
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .Select(u => new UnitDto
                    {
                        UnitId = u.UnitId,
                        UnitNumber = u.UnitNumber,
                        UnitStatus = u.UnitStatus,
                        PropertyId = u.PropertyId,
                        PropertySubTypeId = u.PropertySubTypeId,
                        AreaSize = u.AreaSize,
                        Bathrooms = u.Bathrooms,
                        MonthlyRent = u.MonthlyRent,
                        Description = u.Description,
                        Bedrooms = u.Bedrooms,
                        IsActive = u.IsActive,
                    }).ToListAsync();

            return new PagedResultDto<UnitDto>
            {
                Items = units,
                TotalCount = totalCount,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)paginationParams.PageSize)
            };
        }
        public async Task<PagedResultDto<UnitDto>> GetAllByPropertyIdAsync(int propertyId, PaginationParams paginationParams)
        {
            var totalCount = await _context.Units.Where(u => u.IsActive && u.PropertyId == propertyId).CountAsync();

            var units = await _context.Units.Where(u => u.IsActive && u.PropertyId == propertyId)
                  .OrderBy(u => u.UnitId)
                  .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                   .Take(paginationParams.PageSize)
                  .Select(u => new UnitDto
                  {
                      UnitId = u.UnitId,
                      UnitNumber = u.UnitNumber,
                      UnitStatus = u.UnitStatus,
                      PropertyId = u.PropertyId,
                      PropertySubTypeId = u.PropertySubTypeId,
                      AreaSize = u.AreaSize,
                      Bathrooms = u.Bathrooms,
                      MonthlyRent = u.MonthlyRent,
                      Description = u.Description,
                      Bedrooms = u.Bedrooms,
                      IsActive = u.IsActive,
                  }).ToListAsync();

            return new PagedResultDto<UnitDto>
            {
                Items = units,
                TotalCount = totalCount,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)paginationParams.PageSize)
            };
        }
        public Task<UnitDto?> GetByIdAsync(int unitId)
        {
            return _context.Units.Where(u => u.UnitId == unitId).Select(u => new UnitDto
            {
                UnitId = u.UnitId,
                UnitNumber = u.UnitNumber,
                UnitStatus = u.UnitStatus,
                PropertyId = u.PropertyId,
                PropertySubTypeId = u.PropertySubTypeId,
                AreaSize = u.AreaSize,
                Bathrooms = u.Bathrooms,
                MonthlyRent = u.MonthlyRent,
                Description = u.Description,
                Bedrooms = u.Bedrooms,
                IsActive = u.IsActive,
            }).FirstOrDefaultAsync();
        }
        public async Task<bool> ActivateAsync(int unitId)
        {
            return await _context.Units.Where(u => u.UnitId == unitId)
                                   .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsActive, true)) > 0;
        }
        public async Task<bool> DeactivateAsync(int unitId)
        {
            return await _context.Units.Where(u => u.UnitId == unitId)
                                   .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsActive, false)) > 0;
        }
        public Task AddAsync(Unit unit)
        {
            _context.Units.Add(unit);
            return _context.SaveChangesAsync();
        }          
        public Task UpdateAsync()
        {
            return _context.SaveChangesAsync();
        }
      
        public Task<bool> IsPropertyActiveAsync(int propertyId)
        {
            return _context.Properties.AnyAsync(p => p.PropertyId == propertyId && p.IsActive);
        }    
      
        public Task<Unit?> GetEntityByIdAsync(int unitId)
        {
            return _context.Units.FirstOrDefaultAsync(u => u.UnitId == unitId);
        }
        public Task<bool> IsPropertySubTypeValidAsync(int propertyId, int propertySubTypeId)
        {
            return _context.Properties.AnyAsync(p => p.PropertyId == propertyId
                                                && p.PropertyType.PropertySubTypes
                                                .Any(pst => pst.PropertySubTypeId == propertySubTypeId));
        }
        public Task<bool> IsUnitNumberExistAsync(int propertyId, string unitNumber)
        {
            return _context.Units.AnyAsync(u => u.PropertyId == propertyId && u.UnitNumber == unitNumber);
        }
        public Task<bool> IsUnitNumberExistAsync(int propertyId, int unitId, string unitNumber)
        {
            return _context.Units.AnyAsync(u => u.PropertyId == propertyId && 
                                           u.UnitId != unitId && u.UnitNumber == unitNumber);
        }

        public Task<int?> GetPropertyIdByUnitIdAsync(int unitId)
        {
            return _context.Units
                .Where(u => u.UnitId == unitId)
                .Select(u => (int?)u.PropertyId)
                .FirstOrDefaultAsync();
        }
    }
}
