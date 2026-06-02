using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class OrderService : IOrderService
{
#region Fields

    private readonly IOrderRepository _orderRepository;
    private readonly IGameRepository _gameRepository;
    private readonly ILibraryRepository _libraryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

#endregion
#region Constructor




    public OrderService(
        IOrderRepository orderRepository,
        IGameRepository gameRepository,
        ILibraryRepository libraryRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _gameRepository = gameRepository;
        _libraryRepository = libraryRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

#endregion
#region Public Methods




    public async Task<Order> BuyGamesAsync(Guid userId, IEnumerable<Guid> gameIds, CancellationToken cancellationToken = default)
    {
        var requestedGameIds = gameIds.Distinct().ToList();
        if (!requestedGameIds.Any())
            throw new ValidationException("No games selected");

        var userExists = await _userRepository.ExistsAsync(userId, cancellationToken);
        if (!userExists)
            throw new NotFoundException("User not found");

        var games = await _gameRepository.GetActiveByIdsAsync(requestedGameIds, cancellationToken);
        var foundGameIds = games.Select(g => g.Id).ToHashSet();
        var missingGameIds = requestedGameIds.Where(id => !foundGameIds.Contains(id)).ToList();
        if (missingGameIds.Any())
            throw new NotFoundException("One or more selected games do not exist");

        var outOfStockGame = games.FirstOrDefault(g => g.Stock <= 0);
        if (outOfStockGame is not null)
            throw new ConflictException($"Game '{outOfStockGame.Title}' is out of stock");

        var ownedGameIds = await _libraryRepository.GetOwnedGameIdsAsync(userId, cancellationToken);
        var gamesToBuy = games.Where(g => !ownedGameIds.Contains(g.Id)).ToList();

        if (!gamesToBuy.Any())
            throw new ConflictException("All selected games are already owned");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending",
            TotalPrice = gamesToBuy.Sum(g => g.Price),
            OrderItems = gamesToBuy.Select(g => new OrderItem
            {
                Id = Guid.NewGuid(),
                GameId = g.Id,
                Price = g.Price
            }).ToList()
        };

        await _orderRepository.AddAsync(order, cancellationToken);

        foreach (var game in gamesToBuy)
        {
            await _gameRepository.DecrementStockAsync(game.Id, 1, cancellationToken);
            await _libraryRepository.AddAsync(new LibraryItem
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                GameId = game.Id,
                AcquiredAt = DateTime.UtcNow
            }, cancellationToken);
        }

        order.Status = "Completed";
        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var persistedOrder = await _orderRepository.GetByIdAsync(order.Id, cancellationToken);
        return persistedOrder ?? order;
    }

    public async Task<Guid> CreateOrderAsync(Guid userId, IEnumerable<Guid> gameIds, CancellationToken cancellationToken = default)
    {
        var order = await BuyGamesAsync(userId, gameIds, cancellationToken);
        return order.Id;
    }

    public Task<IReadOnlyList<Order>> GetOrderHistoryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _orderRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task UpdateOrderStatusAsync(Guid orderId, string nextStatus, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            throw new NotFoundException("Order not found");

        if (!string.Equals(order.Status, "Pending", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(nextStatus, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException($"Invalid order status transition from {order.Status} to {nextStatus}");
        }

        order.Status = "Completed";
        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }



#endregion
}
