using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;


namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Validators
{
    public class CreatePropertySubTypeValidator : AbstractValidator<CreatePropertySubTypeDto>
    {
        public CreatePropertySubTypeValidator()
        {
            RuleFor(pst => pst.PropertyTypeId)
                .GreaterThan(0)
                .WithMessage("Invalid property type ID.");

            RuleFor(pst => pst.SubTypeName)
                .NotEmpty()
                .WithMessage("Property SubType Name is required.")
                .MaximumLength(40)
                .WithMessage("Property SubType Name cannot exceed 40 characters.");

        }
    }
}
