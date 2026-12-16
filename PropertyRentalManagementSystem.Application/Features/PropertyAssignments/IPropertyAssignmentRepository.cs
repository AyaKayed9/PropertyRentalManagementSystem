namespace PropertyRentalManagementSystem.Application.Features.PropertyAssignments
{
    public interface IPropertyAssignmentRepository
    {
        Task<bool> IsAssignedToUserAsync(int propertyId, int userId);
    }
}
