using Microsoft.AspNetCore.Authorization;
using PropertyRentalManagementSystem.API.Authorization.Requirements;
using PropertyRentalManagementSystem.Application.Features.PropertyAssignments;
using System.Security.Claims;

namespace PropertyRentalManagementSystem.API.Authorization.Handlers
{
    public class PropertyAssignmentHandler : AuthorizationHandler<PropertyAssignmentRequirement, int>
    {
        private readonly IPropertyAssignmentRepository _propertyAssignmentRepository;

        public PropertyAssignmentHandler(IPropertyAssignmentRepository propertyAssignmentRepository)
        {
            _propertyAssignmentRepository = propertyAssignmentRepository;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PropertyAssignmentRequirement requirement,
            int propertyId)
        {
            if (context.User.IsInRole("Administrator"))
            {
                context.Succeed(requirement);
                return;
            }

            var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return;
            }

            bool isAssigned = await _propertyAssignmentRepository.IsAssignedToUserAsync(propertyId, userId);

            if (isAssigned)
            {
                context.Succeed(requirement);
            }
        }
    }
}
