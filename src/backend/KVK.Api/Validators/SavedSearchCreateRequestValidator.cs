using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class SavedSearchCreateRequestValidator : AbstractValidator<SavedSearchCreateRequest>
{
    public SavedSearchCreateRequestValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty();

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x.MinArea)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinArea.HasValue);

        RuleFor(x => x.MaxArea)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxArea.HasValue);

        RuleFor(x => x)
            .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice <= x.MaxPrice)
            .WithMessage("MinPrice must be less than or equal to MaxPrice.");

        RuleFor(x => x)
            .Must(x => !x.MinArea.HasValue || !x.MaxArea.HasValue || x.MinArea <= x.MaxArea)
            .WithMessage("MinArea must be less than or equal to MaxArea.");

        RuleFor(x => x.District)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.District));
    }
}
