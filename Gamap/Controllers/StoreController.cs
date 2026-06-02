using GameStore.Core.Features.Games.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

public class StoreController : Controller
{
    #region Fields

    private readonly IMediator _mediator;

    #endregion

    #region Constructor

    public StoreController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region Actions

    public async Task<IActionResult> Games()
    {
        var response = await _mediator.Send(new GetGamesQuery());
        return View(response.Data);
    }

    #endregion
}
