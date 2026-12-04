
namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class PropertyOwnership
{
    public int PropertyId { get; set; }
    public int OwnerId { get; set; }
    public decimal OwnershipPercentage { get; set; }
    public PropertyOwner Owner { get; set; } = null!;
    public Property Property { get; set; } = null!;
}
