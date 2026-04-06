using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class PropertyMediaRequestValidator : AbstractValidator<PropertyMediaRequest>
{
    public PropertyMediaRequestValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Url must be an absolute URL.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10000);
    }
}
