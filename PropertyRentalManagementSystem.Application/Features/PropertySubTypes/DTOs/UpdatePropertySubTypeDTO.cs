

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs
{
    public class UpdatePropertySubTypeDTO
    {
        public int PropertyTypeId { get; set; }
        public string SubTypeName { get; set; } = null!;
    }
}
