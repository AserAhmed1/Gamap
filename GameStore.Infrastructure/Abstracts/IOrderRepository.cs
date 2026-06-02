using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Abstracts;

public interface IOrderRepository
{
    #region Members
    Task<Guid> AddAsync(Order order, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    #endregion
}
