using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Users.Validators
{
    public class UpdateUserRolesValidator : AbstractValidator<UpdateUserRolesDto>
    {
        public UpdateUserRolesValidator() 
        {
            RuleFor(dto => dto.RoleIds)
                .NotEmpty()
                .WithMessage("At least one role must be selected.");

            RuleForEach(dto => dto.RoleIds)
                .GreaterThan((short)0)
                .WithMessage("Role IDs must be greater than zero.");
        }
    }
}
