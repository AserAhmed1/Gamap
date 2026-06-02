using GameStore.Core.Features.Games.Commands;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class DeleteGameHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public DeleteGameHandler(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public async Task<bool> Handle(DeleteGameCommand command)
    {
        var game = await _db.Games.FirstOrDefaultAsync(g => g.Id == command.Id && g.IsActive);
        if (game == null)
            return false;

        game.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    #endregion
}
