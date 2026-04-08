using FluentValidation;
using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Features.Games.Validators;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations
{
    public class UpdateGameHandler
    {
        private readonly AppDbContext _db;
        private readonly IValidator<UpdateGameCommand> _validator;

        public UpdateGameHandler(AppDbContext db, IValidator<UpdateGameCommand> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task<bool> Handle(UpdateGameCommand command)
        {
            await _validator.ValidateAndThrowAsync(command);

            var game = await _db.Games
                .FirstOrDefaultAsync(g => g.Id == command.Id && g.IsActive);

            if (game == null)
                return false;

            game.Title = command.Title;
            game.Description = command.Description;
            game.Price = command.Price;
            game.CategoryId = command.CategoryId;

            await _db.SaveChangesAsync();
            return true;
        }
    }
}