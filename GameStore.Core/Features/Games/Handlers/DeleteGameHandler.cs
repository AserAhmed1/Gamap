using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class DeleteGameHandler : IRequestHandler<DeleteGameCommand, ApiResponse<bool>>
{
#region Fields
    private readonly IGameService _gameService;

#endregion
#region Constructor

    public DeleteGameHandler(IGameService gameService) => _gameService = gameService;

#endregion
#region Handle

    public async Task<ApiResponse<bool>> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        var result = await _gameService.DeleteGameAsync(request.Id, cancellationToken);
        return result ? ApiResponse<bool>.Success(true, "Game deleted successfully") : ApiResponse<bool>.Fail("Game not found");
    }


#endregion
}
