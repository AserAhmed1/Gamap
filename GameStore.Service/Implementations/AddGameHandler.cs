using FluentValidation;
using GameStore.Core.Features.Games.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;

namespace GameStore.Service.Implementations;

public sealed class AddGameHandler
{
    #region Fields

    private readonly AppDbContext _db;
    private readonly IValidator<CreateGameRequest> _validator;

    #endregion

    #region Constructor

    public AddGameHandler(AppDbContext db, IValidator<CreateGameRequest> validator)
    {
        _db = db;
        _validator = validator;
    }

    #endregion

    #region Public Methods

    public async Task<Guid> Handle(AddGameCommand command)
    {
        await _validator.ValidateAndThrowAsync(command.Request);

        var game = new Game
        {
            Id = Guid.NewGuid(),
            Title = command.Request.Title,
            Description = command.Request.Description,
            Price = command.Request.Price,
            CategoryId = command.Request.CategoryId,
            ReleaseDate = DateTime.UtcNow,
            CoverImageUrl = string.Empty,
            IsActive = true
        };

        _db.Games.Add(game);
        await _db.SaveChangesAsync();
        return game.Id;
    }

    #endregion
}
