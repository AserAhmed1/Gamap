using AutoMapper;
using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class UpdateGameHandler : IRequestHandler<UpdateGameCommand, ApiResponse<bool>>
{
#region Fields
    private readonly IGameService _gameService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public UpdateGameHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<bool>> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var existingGame = await _gameService.GetGameDetailsAsync(request.Id, cancellationToken);
        if (existingGame is null)
            return ApiResponse<bool>.Fail("Game not found");
        _mapper.Map(request, existingGame);
        var result = await _gameService.UpdateGameAsync(existingGame, cancellationToken);
        return ApiResponse<bool>.Success(result, "Game updated successfully");
    }


#endregion
}
