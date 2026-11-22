
namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs
{
    public class PropertySubTypeDTO
    {
        public int PropertySubTypeId { get; set; }
        public int PropertyTypeId { get; set; }
        public string SubTypeName { get; set; } = null!;
    }
}
