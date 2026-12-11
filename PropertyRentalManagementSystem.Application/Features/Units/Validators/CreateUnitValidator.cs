using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
public class CreateUnitValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitValidator()
    {
        RuleFor(unit => unit.PropertyId)
            .GreaterThan(0)
            .WithMessage("Invalid property ID.");

        RuleFor(unit => unit.PropertySubTypeId)
            .GreaterThan(0)
            .WithMessage("Invalid property subtype ID.");

        RuleFor(unit => unit.UnitNumber)
            .Must(number => !string.IsNullOrWhiteSpace(number))
            .WithMessage("Unit number is required.")
            .MaximumLength(20)
            .WithMessage("Unit number cannot exceed 20 characters.");

        RuleFor(unit => unit.AreaSize)
            .GreaterThan(0)
            .When(unit => unit.AreaSize.HasValue)
            .WithMessage("Area size must be greater than zero.");       

        RuleFor(unit => unit.MonthlyRent)
            .GreaterThan(0)
            .WithMessage("Monthly rent must be greater than zero.");

        RuleFor(unit => unit.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters.");
    }
}