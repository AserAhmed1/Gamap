using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Abstracts;

public interface IGameRepository
{
    #region Members

    Task<(IReadOnlyList<Game> Items, int TotalCount)> SearchAsync(
    string? search,
    int? categoryId,
    decimal? minPrice,
    decimal? maxPrice,
    int page,
    int pageSize,
    CancellationToken cancellationToken = default);
    
    Task<Game?> GetDetailsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Game?> GetByIdAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<Game?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetActiveByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(Game game, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Game game, CancellationToken cancellationToken = default);
    Task DecrementStockAsync(Guid gameId, int quantity, CancellationToken cancellationToken = default);

    #endregion
}
