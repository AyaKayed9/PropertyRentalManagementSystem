using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Units.DTOs;
public class UpdateUnitValidator : AbstractValidator<UpdateUnitDto>
{
    public UpdateUnitValidator()
    {

        RuleFor(unit => unit.UnitNumber)
            .NotEmpty()
            .WithMessage("Unit number is required.")
            .MaximumLength(20)
            .WithMessage("Unit number cannot exceed 20 characters.");

        RuleFor(unit => unit.AreaSize)
            .GreaterThan(0)
            .When(unit => unit.AreaSize.HasValue)
            .WithMessage("Area size must be greater than zero.");

        RuleFor(unit => unit.UnitStatus)
            .Must(status => status == "Available"
                         || status == "Rented"
                         || status == "UnderMaintenance")
            .WithMessage("Invalid unit status.");

        RuleFor(unit => unit.MonthlyRent)
            .GreaterThan(0)
            .WithMessage("Monthly rent must be greater than zero.");

        RuleFor(unit => unit.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters.");
    }
}