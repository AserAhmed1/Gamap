using GameStore.Data.Entities;

namespace GameStore.Service.Abstracts;

public interface IWishlistService
{
    #region Members

    Task<IReadOnlyList<WishlistItem>> GetUserWishlistAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> AddToWishlistAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    Task<bool> RemoveFromWishlistAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);

    #endregion
}
