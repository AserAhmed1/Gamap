using GameStore.Core.Wrappers;

namespace GameStore.Core.Features.Games.Queries;


public class GetGamesQuery : PaginationRequest

{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}