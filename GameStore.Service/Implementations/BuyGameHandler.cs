using GameStore.Core.Features.Orders.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class BuyGameHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public BuyGameHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<OrderDto> Handle(BuyGameCommand command)
    {
        var games = await _db.Games
            .Where(g => command.GameIds.Contains(g.Id) && g.IsActive)
            .ToListAsync();

        if (games.Count != command.GameIds.Count)
            throw new InvalidOperationException("One or more games not found.");

        var alreadyOwned = await _db.LibraryItems
            .AnyAsync(li => li.UserId == command.UserId && command.GameIds.Contains(li.GameId));

        if (alreadyOwned)
            throw new InvalidOperationException("You already own one or more of these games.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow,
            TotalPrice = games.Sum(g => g.Price),
            Status = "Completed",
            OrderItems = games.Select(g => new OrderItem
            {
                Id = Guid.NewGuid(),
                GameId = g.Id,
                Price = g.Price
            }).ToList()
        };

        _db.Orders.Add(order);

        var libraryItems = games.Select(g => new LibraryItem
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            GameId = g.Id,
            AcquiredAt = DateTime.UtcNow
        });

        _db.LibraryItems.AddRange(libraryItems);
        await _db.SaveChangesAsync();

        return new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            OrderedAt = order.CreatedAt,
            TotalAmount = order.TotalPrice,
            Status = order.Status,
            Items = order.OrderItems.Select(i => new OrderItemDto
            {
                GameId = i.GameId,
                GameTitle = games.First(g => g.Id == i.GameId).Title,
                PriceAtPurchase = i.Price
            }).ToList()
        };
    }

    #endregion
}
