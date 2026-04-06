using FluentValidation;
using KVK.Api.Contracts;

namespace KVK.Api.Validators;

public class DealUpdateStageRequestValidator : AbstractValidator<DealUpdateStageRequest>
{
    public DealUpdateStageRequestValidator()
    {
        RuleFor(x => x.Stage).IsInEnum();
        RuleFor(x => x.Status).IsInEnum();
    }
}
