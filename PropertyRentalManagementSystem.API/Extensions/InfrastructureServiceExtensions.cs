using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Properties;
using PropertyRentalManagementSystem.Application.Features.PropertyAssignments;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes;
using PropertyRentalManagementSystem.Application.Features.Units;
using PropertyRentalManagementSystem.Application.Features.Users;
using PropertyRentalManagementSystem.Infrastructure.Authentication;
using PropertyRentalManagementSystem.Infrastructure.Data;
using PropertyRentalManagementSystem.Infrastructure.Repositories;

namespace PropertyRentalManagementSystem.API.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<PropertyRentalManagementDBContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IPropertySubTypeRepository, PropertySubTypeRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IPropertyAssignmentRepository, PropertyAssignmentRepository>();
        services.AddScoped<IUnitRepository, UnitRepository>();

        services.AddScoped<IAccessTokenGenerator, AccessTokenGenerator>();
        services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
        return services;
    }
}