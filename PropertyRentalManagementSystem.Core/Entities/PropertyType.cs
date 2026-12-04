namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class PropertyType
{
    public int PropertyTypeId { get; set; }
    public string TypeName { get; set; } = null!;
    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<PropertySubType> PropertySubTypes { get; set; } = new List<PropertySubType>();
}
