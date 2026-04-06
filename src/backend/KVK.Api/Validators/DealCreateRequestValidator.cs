using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class DealCreateRequestValidator : AbstractValidator<DealCreateRequest>
{
    public DealCreateRequestValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty();

        RuleFor(x => x.PropertyId)
            .NotEmpty();

        RuleFor(x => x.AgentName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Amount)
            .GreaterThan(0);

        RuleFor(x => x.CommissionAmount)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(x => x.Amount);
    }
}
