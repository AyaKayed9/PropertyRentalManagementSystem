using Microsoft.AspNetCore.Authorization;
using PropertyRentalManagementSystem.API.Authorization.Handlers;
using PropertyRentalManagementSystem.API.Authorization.Requirements;

namespace PropertyRentalManagementSystem.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddApiAuthorization(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, PropertyAssignmentHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy("PropertyAccess", policy =>
            {
                policy.AddRequirements(new PropertyAssignmentRequirement());
            });
        });

        return services;
    }
}