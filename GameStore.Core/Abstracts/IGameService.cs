using GameStore.Data.Entities;

namespace GameStore.Service.Abstracts;

public interface IGameService
{
    #region Members

    Task<(IReadOnlyList<Game> Items, int TotalCount)> SearchGamesAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Game?> GetGameDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> AddGameAsync(Game game, CancellationToken cancellationToken = default);
    Task<bool> UpdateGameAsync(Game game, CancellationToken cancellationToken = default);
    Task<bool> DeleteGameAsync(Guid id, CancellationToken cancellationToken = default);
    Task DecrementStockAsync(Guid gameId, int quantity, CancellationToken cancellationToken = default);
    #endregion
}
