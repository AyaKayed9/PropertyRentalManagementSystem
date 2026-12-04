using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Features.PropertyAssignments.Interfaces;
using PropertyRentalManagementSystem.Infrastructure.Data;

namespace PropertyRentalManagementSystem.Infrastructure.Repositories
{
    public class PropertyAssignmentRepository : IPropertyAssignmentRepository
    {
        private readonly PropertyRentalManagementDBContext _context;
        public PropertyAssignmentRepository(PropertyRentalManagementDBContext context)
        {
            _context = context;
        }
        public Task<bool> IsAssignedToUserAsync(int propertyId, int userId)
        {
            return _context.PropertyAssignments
                .AnyAsync(ps => ps.UserId == userId && ps.PropertyId == propertyId && ps.EndedAt == null);

        }
    }
}
