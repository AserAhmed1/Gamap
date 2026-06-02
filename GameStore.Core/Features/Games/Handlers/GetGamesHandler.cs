using AutoMapper;
using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class GetGamesHandler : IRequestHandler<GetGamesQuery, ApiResponse<PaginatedResult<GameDto>>>
{
#region Fields

    private readonly IGameService _gameService;
    private readonly IMapper _mapper;

#endregion
#region Constructor




    public GetGamesHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }

#endregion
#region Handle




    public async Task<ApiResponse<PaginatedResult<GameDto>>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _gameService.SearchGamesAsync(
            request.Search,
            request.CategoryId,
            request.MinPrice,
            request.MaxPrice,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<GameDto>>(items);
        var result = new PaginatedResult<GameDto>
        {
            Items = dtos.ToList(),
            TotalCount = totalCount,
            CurrentPage = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)Math.Max(request.PageSize, 1))
        };

        return ApiResponse<PaginatedResult<GameDto>>.Success(result);
    }



#endregion
}
