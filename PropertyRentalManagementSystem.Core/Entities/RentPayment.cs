using System;
using System.Collections.Generic;

namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class RentPayment
{
    public int RentPaymentId { get; set; }

    public int LeaseId { get; set; }

    public decimal Amount { get; set; }

    public DateOnly PaymentDate { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string? Notes { get; set; }

    public Lease Lease { get; set; } = null!;

    public ICollection<RentPaymentAllocation> RentPaymentAllocations { get; set; } = new List<RentPaymentAllocation>();
}
