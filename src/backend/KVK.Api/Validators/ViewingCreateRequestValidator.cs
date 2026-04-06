using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class ViewingCreateRequestValidator : AbstractValidator<ViewingCreateRequest>
{
    public ViewingCreateRequestValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty();

        RuleFor(x => x.PropertyId)
            .NotEmpty();

        RuleFor(x => x.AgentName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.ScheduledAtUtc)
            .GreaterThan(DateTime.UtcNow.AddYears(-1));

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
