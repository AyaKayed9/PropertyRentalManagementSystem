

using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Users.Validators
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator() 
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
        }

    }
}
