using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class LibraryService : ILibraryService
{
#region Fields

    private readonly ILibraryRepository _libraryRepository;
    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;

#endregion
#region Constructor




    public LibraryService(
        ILibraryRepository libraryRepository,
        IGameRepository gameRepository,
        IUnitOfWork unitOfWork)
    {
        _libraryRepository = libraryRepository;
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
    }

#endregion
#region Public Methods




    public Task<IReadOnlyList<LibraryItem>> GetUserLibraryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _libraryRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public Task<IReadOnlyList<Guid>> GetOwnedGameIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _libraryRepository.GetOwnedGameIdsAsync(userId, cancellationToken);
    }

    public async Task AddToLibraryAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        if (await _libraryRepository.ExistsAsync(userId, gameId, cancellationToken))
            throw new ConflictException("User already owns this game");

        var game = await _gameRepository.GetActiveByIdAsync(gameId, cancellationToken);
        if (game is null)
            throw new NotFoundException("Game not found");

        await _libraryRepository.AddAsync(new LibraryItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            GameId = gameId,
            AcquiredAt = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }



#endregion
}
