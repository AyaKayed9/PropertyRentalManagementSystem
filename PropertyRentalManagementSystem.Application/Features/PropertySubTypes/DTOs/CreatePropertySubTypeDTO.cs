

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs
{
    public class CreatePropertySubTypeDTO
    {
        public int PropertyTypeId { get; set; }
        public string SubTypeName { get; set; } = null!;
    }
}
