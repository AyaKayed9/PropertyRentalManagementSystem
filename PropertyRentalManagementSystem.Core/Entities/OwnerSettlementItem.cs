namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class OwnerSettlementItem
{
    public int SettlementItemId { get; set; }

    public int SettlementId { get; set; }

    public int? PropertyId { get; set; }

    public string ItemType { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public Property? Property { get; set; }

    public OwnerSettlement Settlement { get; set; } = null!;
}
