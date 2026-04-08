using GameStore.Api.Base;
using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers
{
    public class GamesController : BaseController
    {
        private readonly GetGamesHandler _handler;
        private readonly AddGameHandler _addGameHandler;
        private readonly UpdateGameHandler _updateGameHandler;

        public GamesController(GetGamesHandler handler, AddGameHandler addGameHandler, UpdateGameHandler updateGameHandler)
        {
            _handler = handler;
            _addGameHandler = addGameHandler;
            _updateGameHandler = updateGameHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetGames([FromQuery] GetGamesQuery query)
        {
            var result = await _handler.Handle(query);
            return Ok(ApiResponse<PaginatedResult<GameDto>>.Success(result, "Games retrieved."));
        }

        [HttpPost]
        public async Task<IActionResult> AddGame(CreateGameRequest request)
        {
            var id = await _addGameHandler.Handle(new AddGameCommand { Request = request });
            return Ok(ApiResponse<Guid>.Success(id, "Game created"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGame(Guid id, UpdateGameCommand command)
        {
            if (id != command.Id)
                return BadRequest(ApiResponse<object>.Fail("Invalid Id"));
            var updated = await _updateGameHandler.Handle(command);
            if (!updated)
                return NotFound(ApiResponse<object>.Fail("Game not found"));
            return Ok(ApiResponse<object>.Success(null, "Game updated"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(Guid id, [FromServices] DeleteGameHandler deleteHandler)
        {
            var deleted = await deleteHandler.Handle(new DeleteGameCommand { Id = id });
            if (!deleted)
                return NotFound(ApiResponse<object>.Fail("Game not found"));
            return Ok(ApiResponse<object>.Success(null, "Game deleted"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            Guid id,
             [FromServices] GetGameDetailsHandler handler)
                {
                var result = await handler.Handle(new GetGameDetailsQuery
                {
                    Id = id
                });

            if (result == null)
                return NotFound(ApiResponse<object>.Fail("Game not found"));

            return Ok(ApiResponse<GameDetailDto>.Success(result, "Game details retrieved"));
        }

    }
}