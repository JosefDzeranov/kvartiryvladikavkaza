using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class ClientUpdateRequestValidator : AbstractValidator<ClientUpdateRequest>
{
    public ClientUpdateRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(x => x.BudgetMin)
            .GreaterThanOrEqualTo(0)
            .When(x => x.BudgetMin.HasValue);

        RuleFor(x => x.BudgetMax)
            .GreaterThanOrEqualTo(0)
            .When(x => x.BudgetMax.HasValue);

        RuleFor(x => x)
            .Must(x => !x.BudgetMin.HasValue || !x.BudgetMax.HasValue || x.BudgetMin <= x.BudgetMax)
            .WithMessage("BudgetMin must be less than or equal to BudgetMax.");

        RuleFor(x => x.PreferredDistrict)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.PreferredDistrict));

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
