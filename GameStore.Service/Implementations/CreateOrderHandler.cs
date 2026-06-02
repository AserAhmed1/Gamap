using GameStore.Core.Features.Orders.Commands;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class CreateOrderHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public CreateOrderHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<Guid> Handle(CreateOrderCommand command)
    {
        var user = await _db.Users.FindAsync(command.UserId);
        if (user == null)
            throw new Exception("User not found");

        var games = await _db.Games
            .Where(g => command.GameIds.Contains(g.Id) && g.IsActive)
            .ToListAsync();

        if (games.Count != command.GameIds.Count)
            throw new Exception("Some games not found");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow,
            TotalPrice = games.Sum(g => g.Price),
            OrderItems = games.Select(g => new OrderItem
            {
                Id = Guid.NewGuid(),
                GameId = g.Id,
                Price = g.Price
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order.Id;
    }

    #endregion
}
