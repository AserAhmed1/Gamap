using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
#region Fields

    private readonly AppDbContext _db;

#endregion
#region Constructor




    public OrderRepository(AppDbContext db)
    {
        _db = db;
    }

#endregion
#region Public Methods




    public async Task<Guid> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _db.Orders.AddAsync(order, cancellationToken);
        return order.Id;
    }

    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Game)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Game)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(order).State == EntityState.Detached)
            _db.Orders.Update(order);

        return Task.CompletedTask;
    }



#endregion
}
