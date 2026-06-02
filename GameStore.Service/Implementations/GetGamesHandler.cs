using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetGamesHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetGamesHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<PaginatedResult<GameDto>> Handle(GetGamesQuery query)
    {
        var q = _db.Games.Where(g => g.IsActive).Include(g => g.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(g => g.Title.ToLower().Contains(query.Search.ToLower()));

        if (query.CategoryId.HasValue)
            q = q.Where(g => g.CategoryId == query.CategoryId);

        if (query.MinPrice.HasValue)
            q = q.Where(g => g.Price >= query.MinPrice);

        if (query.MaxPrice.HasValue)
            q = q.Where(g => g.Price <= query.MaxPrice);

        var totalCount = await q.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(g => new GameDto
            {
                Id = g.Id,
                Title = g.Title,
                Price = g.Price,
                Category = g.Category.Name
            })
            .ToListAsync();

        return new PaginatedResult<GameDto>
        {
            Items = items,
            TotalCount = totalCount,
            TotalPages = totalPages,
            CurrentPage = query.Page,
            PageSize = query.PageSize
        };
    }

    #endregion
}
