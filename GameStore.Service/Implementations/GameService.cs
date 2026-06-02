using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class GameService : IGameService
{
#region Fields

    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;

#endregion
#region Constructor




    public GameService(IGameRepository gameRepository, IUnitOfWork unitOfWork)
    {
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
    }

#endregion
#region Public Methods




    public Task<(IReadOnlyList<Game> Items, int TotalCount)> SearchGamesAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return _gameRepository.SearchAsync(search, categoryId, minPrice, maxPrice, page, pageSize, cancellationToken);
    }

    public Task<Game?> GetGameDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _gameRepository.GetDetailsByIdAsync(id, cancellationToken);
    }

    public async Task<Guid> AddGameAsync(Game game, CancellationToken cancellationToken = default)
    {
        ValidateGame(game);
        var gameId = await _gameRepository.AddAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return gameId;
    }

    public async Task<bool> UpdateGameAsync(Game game, CancellationToken cancellationToken = default)
    {
        ValidateGame(game);
        var updated = await _gameRepository.UpdateAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return updated;
    }

    public async Task<bool> DeleteGameAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await _gameRepository.SoftDeleteAsync(id, cancellationToken);
        if (deleted)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return deleted;
    }

    public async Task DecrementStockAsync(Guid gameId, int quantity, CancellationToken cancellationToken = default)
    {
        await _gameRepository.DecrementStockAsync(gameId, quantity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

#endregion
#region Private Methods




    private static void ValidateGame(Game game)
    {
        if (string.IsNullOrWhiteSpace(game.Title))
            throw new ValidationException("Game title is required");

        if (game.Price < 0)
            throw new ValidationException("Game price cannot be negative");

        if (game.Stock < 0)
            throw new ValidationException("Game stock cannot be negative");
    }



#endregion
}
