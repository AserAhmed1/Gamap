using GameStore.Core.Exceptions;
using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
#region Fields

    private readonly AppDbContext _db;

#endregion
#region Constructor




    public GameRepository(AppDbContext db)
    {
        _db = db;
    }

#endregion
#region Public Methods




    public async Task<(IReadOnlyList<Game> Items, int TotalCount)> SearchAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Games
            .Where(g => g.IsActive)
            .Include(g => g.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(g => g.Title.ToLower().Contains(search.ToLower()));

        if (categoryId.HasValue)
            query = query.Where(g => g.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(g => g.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(g => g.Price <= maxPrice.Value);

        var safePage = page <= 0 ? 1 : page;
        var safePageSize = pageSize <= 0 ? 10 : pageSize;

        if (safePage != page)
            LogInvalidValue(nameof(page), page, safePage);

        if (safePageSize != pageSize)
            LogInvalidValue(nameof(pageSize), pageSize, safePageSize);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Game?> GetDetailsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Games
            .Include(g => g.Category)
            .FirstOrDefaultAsync(g => g.Id == id && g.IsActive, cancellationToken);

    public Task<Game?> GetByIdAsync(Guid gameId, CancellationToken cancellationToken = default) =>
        _db.Games.FirstOrDefaultAsync(g => g.Id == gameId, cancellationToken);

    public Task<Game?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Games.FirstOrDefaultAsync(g => g.Id == id && g.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Game>> GetActiveByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _db.Games
            .Where(g => ids.Contains(g.Id) && g.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var game = await GetActiveByIdAsync(id, cancellationToken);
        if (game is null)
            return false;

        game.IsActive = false;
        return true;
    }

    public async Task<Guid> AddAsync(Game game, CancellationToken cancellationToken = default)
    {
        await _db.Games.AddAsync(game, cancellationToken);
        return game.Id;
    }

    public Task<bool> UpdateAsync(Game game, CancellationToken cancellationToken = default)
    {
        _db.Games.Update(game);
        return Task.FromResult(true);
    }

    public async Task DecrementStockAsync(Guid gameId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
            throw new ValidationException("Quantity must be greater than zero.");

        var game = await GetActiveByIdAsync(gameId, cancellationToken);
        if (game is null)
            throw new NotFoundException("Game not found");

        if (game.Stock - quantity < 0)
            throw new ConflictException($"Game '{game.Title}' is out of stock");

        game.Stock -= quantity;
    }

#endregion
#region Private Methods




    private static void LogInvalidValue(string name, int invalidValue, int correctedValue)
    {
        if (!IsDevelopment())
            return;

        System.Diagnostics.Trace.TraceWarning(
            "Invalid pagination value received for {0}: {1}. Corrected to {2}.",
            name,
            invalidValue,
            correctedValue);
    }

    private static bool IsDevelopment() =>
        string.Equals(
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"),
            "Development",
            StringComparison.OrdinalIgnoreCase);



#endregion
}
