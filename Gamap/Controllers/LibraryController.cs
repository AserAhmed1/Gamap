using GameStore.Core.Features.Library.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibraryController : ControllerBase
{
    #region Fields

    private readonly GetUserLibraryHandler _handler;

    #endregion

    #region Constructor

    public LibraryController(GetUserLibraryHandler handler)
    {
        _handler = handler;
    }

    #endregion

    #region Actions

    [HttpGet]
    public async Task<IActionResult> GetLibrary([FromQuery] Guid userId)
    {
        var result = await _handler.Handle(new GetUserLibraryQuery { UserId = userId });
        return Ok(ApiResponse<List<LibraryGameDto>>.Success(result));
    }

    #endregion
}
