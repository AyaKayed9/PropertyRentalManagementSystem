using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Units.Mappings
{
    public static class UnitMappingExtensions
    {
        public static Unit ToEntity(this CreateUnitDto dto)
        {
            return new Unit
            {
                PropertyId = dto.PropertyId,
                PropertySubTypeId = dto.PropertySubTypeId,
                UnitNumber = dto.UnitNumber,
                UnitStatus = "Available",
                AreaSize = dto.AreaSize,
                Bathrooms = dto.Bathrooms,
                Bedrooms = dto.Bedrooms,
                Description = dto.Description,
                MonthlyRent = dto.MonthlyRent,
                IsActive = true
            };
        }
        public static UnitDto ToDto(this Unit unit)
        {
            return new UnitDto
            {
                UnitId = unit.UnitId,
                PropertyId = unit.PropertyId,
                PropertySubTypeId = unit.PropertySubTypeId,
                AreaSize = unit.AreaSize,
                UnitNumber = unit.UnitNumber,
                UnitStatus = unit.UnitStatus,
                Bathrooms = unit.Bathrooms,
                Bedrooms = unit.Bedrooms,
                Description = unit.Description,
                MonthlyRent = unit.MonthlyRent,
                IsActive = unit.IsActive
            };
        }

        public static void UpdateEntity(this UpdateUnitDto dto,Unit unit)
        {           
            unit.MonthlyRent = dto.MonthlyRent;
            unit.Bathrooms = dto.Bathrooms;
            unit.Bedrooms = dto.Bedrooms;
            unit.Description = dto.Description;
            unit.AreaSize = dto.AreaSize;
            unit.UnitNumber = dto.UnitNumber;
            unit.UnitStatus = dto.UnitStatus;
        }
    }
}
