

using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Users.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserValidator()
        {
            RuleFor(user => user.FirstName)
                .NotEmpty()
                .WithMessage("First Name is required.")
                .MaximumLength(50)
                .WithMessage("First Name cannot exceed 50 charachters.");

            RuleFor(user => user.LastName)
                .NotEmpty()
                .WithMessage("Last Name is required.")
                .MaximumLength(50)
                .WithMessage("Last Name cannot exceed 50 charachters.");

            RuleFor(user => user.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .MaximumLength(254)
                .WithMessage("Email cannot exceed 254 charachters.");

            RuleFor(user => user.PhoneNumber)
                 .NotEmpty()
                 .WithMessage("Phone Number is required.")
                 .MaximumLength(20)
                 .WithMessage("Phone Number cannot exceed 20 characters.");

            RuleFor(user => user.RoleIds)
                .NotEmpty()
                .WithMessage("At least one role must be assigned to the user.")
                .Must(roleIds => roleIds.Distinct().Count() == roleIds.Count)
                .WithMessage("Duplicate role IDs are not allowed.");
        }

    }
}
