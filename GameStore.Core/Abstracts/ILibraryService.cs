using GameStore.Data.Entities;

namespace GameStore.Service.Abstracts;

public interface ILibraryService
{
    #region Members

    Task<IReadOnlyList<LibraryItem>> GetUserLibraryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Guid>> GetOwnedGameIdsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddToLibraryAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    #endregion
}
