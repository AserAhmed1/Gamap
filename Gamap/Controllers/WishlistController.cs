using GameStore.Core.Features.Wishlist.Commands;
using GameStore.Core.Features.Wishlist.Queries;
using GameStore.Core.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameStore.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class WishlistController : ControllerBase
{
    #region Fields

    private readonly IMediator _mediator;

    #endregion

    #region Constructor

    public WishlistController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region Actions

    [HttpGet]
    public async Task<IActionResult> GetWishlist()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse<object>.Fail("Unauthorized"));

        var response = await _mediator.Send(new GetUserWishlistQuery { UserId = userId.Value });
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddToWishlist([FromBody] AddWishlistItemCommand command)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse<object>.Fail("Unauthorized"));

        command.UserId = userId.Value;
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveFromWishlist([FromQuery] Guid gameId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse<object>.Fail("Unauthorized"));

        var response = await _mediator.Send(new RemoveWishlistItemCommand { UserId = userId.Value, GameId = gameId });
        return Ok(response);
    }

    #endregion

    #region Helpers

    private Guid? GetUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    #endregion
}
