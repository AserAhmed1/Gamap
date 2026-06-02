using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class WishlistRepository : IWishlistRepository
{
#region Fields

    private readonly AppDbContext _db;

#endregion
#region Constructor




    public WishlistRepository(AppDbContext db)
    {
        _db = db;
    }

#endregion
#region Public Methods




    public async Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.WishlistItems
            .Where(w => w.UserId == userId)
            .Include(w => w.Game)
            .ThenInclude(g => g.Category)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _db.WishlistItems
            .AnyAsync(w => w.UserId == userId && w.GameId == gameId, cancellationToken);
    }

    public async Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default)
    {
        await _db.WishlistItems.AddAsync(item, cancellationToken);
    }

    public async Task RemoveAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        var item = await _db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.GameId == gameId, cancellationToken);

        if (item != null)
        {
            _db.WishlistItems.Remove(item);
        }
    }



#endregion
}
