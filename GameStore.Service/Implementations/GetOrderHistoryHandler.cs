using GameStore.Core.Features.Orders.Queries;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetOrderHistoryHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetOrderHistoryHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<List<OrderDto>> Handle(GetOrderHistoryQuery query)
    {
        return await _db.Orders
            .Where(o => o.UserId == query.UserId)
            .Include(o => o.OrderItems).ThenInclude(i => i.Game)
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

    #endregion
}
