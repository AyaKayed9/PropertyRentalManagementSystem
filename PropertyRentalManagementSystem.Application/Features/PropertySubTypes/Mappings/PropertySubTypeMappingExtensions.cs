
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Mappings
{
    public static class PropertySubTypeMappingExtensions
    {
        public static PropertySubType ToEntity(this CreatePropertySubTypeDto dto)
        {
            return new PropertySubType
            {
                PropertyTypeId = dto.PropertyTypeId,
                SubTypeName = dto.SubTypeName
            };
        }
        public static PropertySubTypeDto ToDto(this PropertySubType pst)
        {
            return new PropertySubTypeDto
            {
                PropertySubTypeId = pst.PropertySubTypeId,
                PropertyTypeId = pst.PropertyTypeId,
                SubTypeName= pst.SubTypeName
            };
        }

        public static void UpdateEntity(this UpdatePropertySubTypeDto dto, PropertySubType pst)
        {
            pst.PropertyTypeId = dto.PropertyTypeId;
            pst.SubTypeName = dto.SubTypeName;               
        }
    }
}
