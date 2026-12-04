
namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PasswordHash { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public PropertyOwner? PropertyOwner { get; set; }

    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public ICollection<Role> Roles { get; set; } = new List<Role>();
    public ICollection<PropertyAssignment> PropertyAssignments { get; set; } = new List<PropertyAssignment>();
}
