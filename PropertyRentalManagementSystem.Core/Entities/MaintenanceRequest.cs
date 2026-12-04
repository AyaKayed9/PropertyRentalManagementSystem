namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class MaintenanceRequest
{
    public int MaintenanceRequestId { get; set; }

    public int PropertyId { get; set; }

    public int? UnitId { get; set; }

    public int? ReportedByTenantId { get; set; }

    public int RecordedByUserId { get; set; }

    public string Description { get; set; } = null!;

    public DateOnly ReportedDate { get; set; }

    public string Priority { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateOnly? ResolutionDate { get; set; }

    public string? Notes { get; set; }

    public ICollection<MaintenanceExpense> MaintenanceExpenses { get; set; } = new List<MaintenanceExpense>();

    public Property Property { get; set; } = null!;

    public User RecordedByUser { get; set; } = null!;

    public Tenant? ReportedByTenant { get; set; }

    public Unit? Unit { get; set; }
}
