
using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Properties.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Properties.Validators
{
    public class CreatePropertyValidator : AbstractValidator<CreatePropertyDto>
    {
        public CreatePropertyValidator()
        {
            RuleFor(property => property.Title)
                .Must(title => !string.IsNullOrWhiteSpace(title))
                .WithMessage("Property title is required.")
                .MaximumLength(150)
                .WithMessage("Property title cannot exceed 150 characters.");

            RuleFor(property => property.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");

            RuleFor(property => property.City)
                .Must(city => !string.IsNullOrWhiteSpace(city))
                .WithMessage("City is required.")
                .MaximumLength(50)
                .WithMessage("City cannot exceed 50 characters.");

            RuleFor(property => property.StreetAddress)
                .Must(streetAddress => !string.IsNullOrWhiteSpace(streetAddress))
                .WithMessage("Street address is required.")
                .MaximumLength(200)
                .WithMessage("Street address cannot exceed 200 characters.");

            RuleFor(property => property.AreaSize)
                .GreaterThan(0)
                .WithMessage("Area size must be greater than zero.");

            RuleFor(property => property.YearBuilt)
                .GreaterThan((short)0)
                .When(property => property.YearBuilt.HasValue)
                .WithMessage("Year built must be greater than zero.")
                .LessThanOrEqualTo((short)DateTime.Now.Year)
                .When(property => property.YearBuilt.HasValue)
                .WithMessage("Year built cannot be in the future.");

            RuleFor(property => property.PropertyTypeId)
                .GreaterThan(0)
                .WithMessage("Invalid property type ID.");
        }
    }
}
