using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class PropertyMediaUploadRequestValidator : AbstractValidator<PropertyMediaUploadRequest>
{
    private static readonly string[] AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif"
    ];

    public PropertyMediaUploadRequestValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .Must(file => file.Length > 0)
            .WithMessage("File is required.")
            .Must(file => file.Length <= 25_000_000)
            .WithMessage("Maximum file size is 25 MB.")
            .Must(file => AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            .WithMessage("Unsupported file type.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10000);
    }
}
