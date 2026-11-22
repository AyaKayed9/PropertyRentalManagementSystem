using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.PropertySubTypes.DTOs;


namespace PropertyRentalManagementSystem.Application.Features.PropertySubTypes.Validators
{
    public class UpdatePropertySubTypeValidator : AbstractValidator<UpdatePropertySubTypeDTO>
    {
        public UpdatePropertySubTypeValidator()
        {
            RuleFor(pst => pst.PropertyTypeId)
                .GreaterThan(0)
                .WithMessage("Invalid property type ID.");

            RuleFor(pst => pst.SubTypeName)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Property SubType Name is required.")
                .MaximumLength(40)
                .WithMessage("Property SubType Name cannot exceed 40 characters.");

        }
    }
}
