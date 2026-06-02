using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Abstracts;

public interface IWishlistRepository
{
    #region Members
    Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    #endregion
}
