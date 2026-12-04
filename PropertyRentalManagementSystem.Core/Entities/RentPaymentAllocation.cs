namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class RentPaymentAllocation
{
    public int AllocationId { get; set; }

    public int RentPaymentId { get; set; }

    public int ChargeId { get; set; }

    public decimal AllocatedAmount { get; set; }

    public RentCharge Charge { get; set; } = null!;

    public RentPayment RentPayment { get; set; } = null!;
}
