using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class InstagramLeadRequestValidator : AbstractValidator<InstagramLeadRequest>
{
    public InstagramLeadRequestValidator()
    {
        RuleFor(x => x.ContactName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(x => x.InstagramUsername)
            .MaximumLength(128)
            .When(x => !string.IsNullOrWhiteSpace(x.InstagramUsername));

        RuleFor(x => x.Message)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Message));

        RuleFor(x => x.Source)
            .IsInEnum();
    }
}
