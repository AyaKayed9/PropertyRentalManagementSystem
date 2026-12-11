using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Auth.Services;
using PropertyRentalManagementSystem.Application.Features.Properties.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Properties.Services;
using PropertyRentalManagementSystem.Application.Features.Properties.Validators;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Services;
using PropertyRentalManagementSystem.Application.Features.Units.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Units.Services;
using PropertyRentalManagementSystem.Application.Features.Users.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Users.Services;

namespace PropertyRentalManagementSystem.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreatePropertyValidator>();

        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IPropertySubTypeService, PropertySubTypeService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUnitService, UnitService>();

        return services;
    }
}