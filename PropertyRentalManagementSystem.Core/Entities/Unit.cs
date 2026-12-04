namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class Unit
{
    public int UnitId { get; set; }
    public int PropertyId { get; set; }
    public int PropertySubTypeId { get; set; }
    public string UnitNumber { get; set; } = null!;
    public decimal? AreaSize { get; set; }
    public byte? Bedrooms { get; set; }
    public byte? Bathrooms { get; set; }
    public decimal MonthlyRent { get; set; }
    public string UnitStatus { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<Lease> Leases { get; set; } = new List<Lease>();
    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public Property Property { get; set; } = null!;
    public PropertySubType PropertySubType { get; set; } = null!;

}
