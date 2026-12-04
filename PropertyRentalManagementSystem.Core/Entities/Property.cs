namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class Property
{
    public int PropertyId { get; set; }
    public int PropertyTypeId { get; set; }
    public string Title { get; set; } = null!;
    public bool IsActive {  get; set; }
    public string? Description { get; set; }
    public string PropertyStatus { get; set; } = null!;
    public string City { get; set; } = null!;
    public string StreetAddress { get; set; } = null!;
    public decimal AreaSize { get; set; }
    public short? YearBuilt { get; set; }
    public ICollection<AgreementProperty> AgreementProperties { get; set; } = new List<AgreementProperty>();
    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public ICollection<OwnerSettlementItem> OwnerSettlementItems { get; set; } = new List<OwnerSettlementItem>();
    public ICollection<PropertyOwnership> PropertyOwnerships { get; set; } = new List<PropertyOwnership>();
    public PropertyType PropertyType { get; set; } = null!;
    public ICollection<Unit> Units { get; set; } = new List<Unit>();
    public ICollection<PropertyAssignment> PropertyAssignments { get; set; } = new List<PropertyAssignment>();
}
