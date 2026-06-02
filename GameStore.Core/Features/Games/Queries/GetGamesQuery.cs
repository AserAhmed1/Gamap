using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Games.Queries;

public class GetGamesQuery : PaginationRequest, IRequest<ApiResponse<PaginatedResult<GameDto>>>
{
    #region Properties

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    #endregion
}
