using AutoMapper;
using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameDetailDto = GameStore.Data.Commons.GameDetailDto;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class GetGamesDetailsHandler : IRequestHandler<GetGameDetailsQuery, ApiResponse<GameDetailDto>>
{
#region Fields
    private readonly IGameService _gameService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public GetGamesDetailsHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<GameDetailDto>> Handle(GetGameDetailsQuery request, CancellationToken cancellationToken)
    {
        var game = await _gameService.GetGameDetailsAsync(request.Id, cancellationToken);
        if (game is null) return ApiResponse<GameDetailDto>.Fail("Game not found");
        return ApiResponse<GameDetailDto>.Success(_mapper.Map<GameDetailDto>(game));
    }


#endregion
}
