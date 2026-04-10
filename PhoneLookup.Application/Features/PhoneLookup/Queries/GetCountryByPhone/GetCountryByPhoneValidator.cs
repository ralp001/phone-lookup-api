using FluentValidation;

namespace PhoneLookup.Application.Features.PhoneLookup.Queries.GetCountryByPhone;

public class GetCountryByPhoneValidator
    : AbstractValidator<GetCountryByPhoneQuery>
{
    public GetCountryByPhoneValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^\d+$").WithMessage("Phone number must contain only digits")
            .MinimumLength(10).WithMessage("Phone number is too short")
            .MaximumLength(15).WithMessage("Phone number is too long");
    }
}