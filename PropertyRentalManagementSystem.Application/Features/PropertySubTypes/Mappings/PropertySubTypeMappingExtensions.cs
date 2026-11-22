
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Mappings
{
    public static class PropertySubTypeMappingExtensions
    {
        public static PropertySubType ToEntity(this CreatePropertySubTypeDTO dto)
        {
            return new PropertySubType
            {
                PropertyTypeId = dto.PropertyTypeId,
                SubTypeName = dto.SubTypeName
            };
        }
        public static PropertySubTypeDTO ToDto(this PropertySubType pst)
        {
            return new PropertySubTypeDTO
            {
                PropertySubTypeId = pst.PropertySubTypeId,
                PropertyTypeId = pst.PropertyTypeId,
                SubTypeName= pst.SubTypeName
            };
        }

        public static void UpdateEntity(this UpdatePropertySubTypeDTO dto, PropertySubType pst)
        {
            pst.PropertyTypeId = dto.PropertyTypeId;
            pst.SubTypeName = dto.SubTypeName;               
        }
    }
}
