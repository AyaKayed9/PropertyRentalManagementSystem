namespace PropertyRentalManagementSystem.Domain.Entities;

public class PropertyAssignment
{
    public int PropertyAssignmentId { get; set; }

    public int PropertyId { get; set; }

    public int UserId { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public virtual Property Property { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}