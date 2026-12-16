using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Auth;
using PropertyRentalManagementSystem.Application.Features.Properties;
using PropertyRentalManagementSystem.Application.Features.Properties.Validators;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes;
using PropertyRentalManagementSystem.Application.Features.Units;
using PropertyRentalManagementSystem.Application.Features.Users;

namespace PropertyRentalManagementSystem.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreatePropertyValidator>();

        services.AddScoped<PropertyService>();
        services.AddScoped<PropertySubTypeService>();
        services.AddScoped<UserService>();
        services.AddScoped<AuthService>();
        services.AddScoped<UnitService>();

        return services;
    }
}