using AutoMapper;
using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Entities;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class AddGameHandler : IRequestHandler<AddGameCommand, ApiResponse<Guid>>
{
#region Fields

    private readonly IGameService _gameService;
    private readonly IMapper _mapper;

#endregion
#region Constructor




    public AddGameHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }

#endregion
#region Handle




    public async Task<ApiResponse<Guid>> Handle(AddGameCommand request, CancellationToken cancellationToken)
    {
        var game = _mapper.Map<Game>(request);
        var id = await _gameService.AddGameAsync(game, cancellationToken);
        return ApiResponse<Guid>.Success(id, "Game added successfully");
    }



#endregion
}
