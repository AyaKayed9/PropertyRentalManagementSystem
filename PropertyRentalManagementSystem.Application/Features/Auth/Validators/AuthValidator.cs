using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Auth.Validators
{
    public class AuthValidator : AbstractValidator<LoginRequestDto>
    {
        public AuthValidator() 
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
