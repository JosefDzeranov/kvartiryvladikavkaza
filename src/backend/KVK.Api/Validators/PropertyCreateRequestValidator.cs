using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class PropertyCreateRequestValidator : AbstractValidator<PropertyCreateRequest>
{
    public PropertyCreateRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(4000);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.AreaSquareMeters)
            .GreaterThan(0);

        RuleFor(x => x.Rooms)
            .GreaterThan(0)
            .When(x => x.Rooms.HasValue);

        RuleFor(x => x.District)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(250);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(x => x.VirtualTourUrl)
            .Must(BeValidAbsoluteUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.VirtualTourUrl))
            .WithMessage("VirtualTourUrl must be an absolute URL.");
    }

    private static bool BeValidAbsoluteUrl(string? input)
    {
        return Uri.TryCreate(input, UriKind.Absolute, out _);
    }
}
