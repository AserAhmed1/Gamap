using GameStore.Core.Features.Library.Queries;
using GameStore.Core.Wrappers;
using GameStore.Service.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibraryController : ControllerBase
{
    private readonly GetUserLibraryHandler _handler;

    public LibraryController(GetUserLibraryHandler handler)
    {
        _handler = handler;
    }

    [HttpGet]
    public async Task<IActionResult> GetLibrary([FromQuery] Guid userId)
    {
        var result = await _handler.Handle(new GetUserLibraryQuery
        {
            UserId = userId
        });

        return Ok(ApiResponse<List<LibraryGameDto>>.Success(result));
    }
}