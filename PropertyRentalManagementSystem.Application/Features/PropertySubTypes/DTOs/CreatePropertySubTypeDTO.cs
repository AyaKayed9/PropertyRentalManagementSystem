

namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs
{
    public class CreatePropertySubTypeDto
    {
        public int PropertyTypeId { get; set; }
        public string SubTypeName { get; set; } = null!;
    }
}
