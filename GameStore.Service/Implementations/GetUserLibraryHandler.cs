using GameStore.Core.Features.Library.Queries;
using GameStore.Core.Wrappers;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetUserLibraryHandler
{
    private readonly AppDbContext _db;

    public GetUserLibraryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<LibraryGameDto>> Handle(GetUserLibraryQuery query)
    {
        return await _db.LibraryItems
            .Where(li => li.UserId == query.UserId)
            .Include(li => li.Game)
            .Select(li => new LibraryGameDto
            {
                GameId = li.GameId,
                Title = li.Game.Title,
                Price = li.Game.Price,
                AcquiredAt = li.AcquiredAt
            })
            .ToListAsync();
    }
}