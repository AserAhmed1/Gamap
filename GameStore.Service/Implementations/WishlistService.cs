using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class WishlistService : IWishlistService
{
#region Fields

    private readonly IWishlistRepository _wishlistRepository;
    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;

#endregion
#region Constructor




    public WishlistService(
        IWishlistRepository wishlistRepository,
        IGameRepository gameRepository,
        IUnitOfWork unitOfWork)
    {
        _wishlistRepository = wishlistRepository;
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
    }

#endregion
#region Public Methods




    public Task<IReadOnlyList<WishlistItem>> GetUserWishlistAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _wishlistRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task<bool> AddToWishlistAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        if (await _wishlistRepository.ExistsAsync(userId, gameId, cancellationToken))
            return true;

        var game = await _gameRepository.GetActiveByIdAsync(gameId, cancellationToken);
        if (game is null) return false;

        await _wishlistRepository.AddAsync(new WishlistItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            GameId = gameId,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RemoveFromWishlistAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        await _wishlistRepository.RemoveAsync(userId, gameId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }



#endregion
}
