using FluentValidation;
using PropertyRentalManagementSystem.Application.Common;

namespace PropertyRentalManagementSystem.Application.Features.Units.Validators
{
    public class PaginationParamsValidator : AbstractValidator<PaginationParams>
    {
        public PaginationParamsValidator()
        {
            RuleFor(p => p.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page Number must be at least 1.");


            RuleFor(p => p.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page Size must be between 1 and 100.");               

        }
    }
}
