using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class ViewingUpdateResultRequestValidator : AbstractValidator<ViewingUpdateResultRequest>
{
    public ViewingUpdateResultRequestValidator()
    {
        RuleFor(x => x.Result).IsInEnum();

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
