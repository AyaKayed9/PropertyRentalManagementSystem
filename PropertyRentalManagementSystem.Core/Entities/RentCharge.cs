using System;
using System.Collections.Generic;

namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class RentCharge
{
    public int ChargeId { get; set; }

    public int LeaseId { get; set; }

    public DateOnly ChargeMonth { get; set; }

    public DateOnly DueDate { get; set; }

    public decimal AmountDue { get; set; }

    public string? Notes { get; set; }

    public Lease Lease { get; set; } = null!;

    public ICollection<RentPaymentAllocation> RentPaymentAllocations { get; set; } = new List<RentPaymentAllocation>();
}
