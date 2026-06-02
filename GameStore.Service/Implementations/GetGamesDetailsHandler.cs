using GameStore.Core.Features.Games.Queries;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetGameDetailsHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetGameDetailsHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<GameDetailDto?> Handle(GetGameDetailsQuery query)
    {
        return await _db.Games
            .Where(g => g.Id == query.Id && g.IsActive)
            .Include(g => g.Category)
            .Select(g => new GameDetailDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                Price = g.Price,
                ReleaseDate = g.ReleaseDate,
                Category = g.Category.Name
            })
            .FirstOrDefaultAsync();
    }

    #endregion
}
