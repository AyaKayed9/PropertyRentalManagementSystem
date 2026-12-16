namespace PropertyRentalManagementSystem.Domain.Entities;

public partial class User
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public virtual PropertyOwner? PropertyOwner { get; set; }
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    public virtual ICollection<PropertyAssignment> PropertyAssignments { get; set; } = new List<PropertyAssignment>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}