using GameStore.Core.Features.Library.Queries;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetUserLibraryHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetUserLibraryHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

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

    #endregion
}
