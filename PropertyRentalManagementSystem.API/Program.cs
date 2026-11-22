using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.API.Middleware;
using PropertyRentalManagementSystem.Application.Features.Properties.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Properties.Services;
using PropertyRentalManagementSystem.Application.Features.Properties.Validators;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Interfaces;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Services;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Validators;
using PropertyRentalManagementSystem.Infrastructure.Data;
using PropertyRentalManagementSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddValidatorsFromAssemblyContaining<CreatePropertyValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdatePropertyValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreatePropertySubTypeValidator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PropertyRentalManagementDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();

builder.Services.AddScoped<IPropertyService, PropertyService>();

builder.Services.AddScoped<IPropertySubTypeRepository, PropertySubTypeRepository>();

builder.Services.AddScoped<IPropertySubTypeService, PropertySubTypeService>();
var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
