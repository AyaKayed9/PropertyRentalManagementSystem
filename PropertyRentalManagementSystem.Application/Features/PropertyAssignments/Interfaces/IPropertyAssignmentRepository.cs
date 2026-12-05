namespace PropertyRentalManagementSystem.Application.Features.PropertyAssignments.Interfaces
{
    public interface IPropertyAssignmentRepository
    {
        Task<bool> IsAssignedToUserAsync(int propertyId, int userId);
    }
}
