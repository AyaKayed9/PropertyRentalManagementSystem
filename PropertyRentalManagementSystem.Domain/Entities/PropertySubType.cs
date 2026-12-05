namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class PropertySubType
{
    public int PropertySubTypeId { get; set; }

    public int PropertyTypeId { get; set; }

    public string SubTypeName { get; set; } = null!;

    public virtual PropertyType PropertyType { get; set; } = null!;

    public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
}