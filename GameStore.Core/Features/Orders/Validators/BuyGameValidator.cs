using FluentValidation;
using GameStore.Core.Features.Orders.Commands;

namespace GameStore.Core.Features.Orders.Validators;

public class BuyGameValidator : AbstractValidator<BuyGameCommand>
{
    public BuyGameValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.GameIds)
            .NotEmpty().WithMessage("At least one game must be selected.")
            .Must(ids => ids.Count <= 10).WithMessage("Cannot buy more than 10 games at once.");
    }
}