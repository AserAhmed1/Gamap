using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class LibraryRepository : ILibraryRepository
{
#region Fields

    private readonly AppDbContext _db;

#endregion
#region Constructor




    public LibraryRepository(AppDbContext db)
    {
        _db = db;
    }

#endregion
#region Public Methods




    public async Task<IReadOnlyList<LibraryItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.LibraryItems
            .Where(li => li.UserId == userId)
            .Include(li => li.Game)
            .ThenInclude(g => g.Category)
            .OrderByDescending(li => li.AcquiredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetOwnedGameIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.LibraryItems
            .Where(li => li.UserId == userId)
            .Select(li => li.GameId)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        return _db.LibraryItems.AnyAsync(li => li.UserId == userId && li.GameId == gameId, cancellationToken);
    }

    public async Task AddAsync(LibraryItem entry, CancellationToken cancellationToken = default)
    {
        await _db.LibraryItems.AddAsync(entry, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<LibraryItem> items, CancellationToken cancellationToken = default)
    {
        await _db.LibraryItems.AddRangeAsync(items, cancellationToken);
    }



#endregion
}
