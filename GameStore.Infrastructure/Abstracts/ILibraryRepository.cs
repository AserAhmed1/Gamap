using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Abstracts;

public interface ILibraryRepository
{
    #region Members
    Task<IReadOnlyList<LibraryItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Guid>> GetOwnedGameIdsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    Task AddAsync(LibraryItem entry, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<LibraryItem> items, CancellationToken cancellationToken = default);
    #endregion
}
