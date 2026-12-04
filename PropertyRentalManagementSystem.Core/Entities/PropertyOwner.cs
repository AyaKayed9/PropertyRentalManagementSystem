

namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class PropertyOwner
{
    public int OwnerId { get; set; }

    public string OwnerCategory { get; set; } = null!;

    public string? EntityType { get; set; }

    public string DisplayName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UserId { get; set; }

    public User? User { get; set; }

    public ICollection<OwnerSettlement> OwnerSettlements { get; set; } = new List<OwnerSettlement>();

    public ICollection<PropertyManagementAgreement> PropertyManagementAgreements { get; set; } = new List<PropertyManagementAgreement>();

    public ICollection<PropertyOwnership> PropertyOwnerships { get; set; } = new List<PropertyOwnership>();
}
