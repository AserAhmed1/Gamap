using GameStore.Core.Features.Orders.Queries;
using GameStore.Core.Wrappers;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetOrderHistoryHandler
{
    private readonly AppDbContext _db;
    public GetOrderHistoryHandler(AppDbContext db) => _db = db;

    public async Task<List<OrderDto>> Handle(GetOrderHistoryQuery query)
    {
        return await _db.Orders
            .Where(o => o.UserId == query.UserId)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Game)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderedAt = o.CreatedAt,
                TotalAmount = o.TotalPrice,
                Status = o.Status,
                Items = o.OrderItems.Select(i => new OrderItemDto
                {
                    GameId = i.GameId,
                    GameTitle = i.Game.Title,
                    PriceAtPurchase = i.Price
                }).ToList()
            })
            .ToListAsync();
    }
}