using FluentValidation;
using GameStore.Core.Features.Orders.Commands;

namespace GameStore.Core.Features.Orders.Validators;

public class BuyGameValidator : AbstractValidator<BuyGameCommand>
{
    #region Constructor

    public BuyGameValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.GameIds).NotEmpty();
    }

    #endregion
}
