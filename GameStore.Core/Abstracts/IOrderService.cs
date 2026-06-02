using GameStore.Data.Entities;

namespace GameStore.Service.Abstracts;

public interface IOrderService
{
    #region Members

    Task<Order> BuyGamesAsync(Guid userId, IEnumerable<Guid> gameIds, CancellationToken cancellationToken = default);
    Task<Guid> CreateOrderAsync(Guid userId, IEnumerable<Guid> gameIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetOrderHistoryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UpdateOrderStatusAsync(Guid orderId, string nextStatus, CancellationToken cancellationToken = default);
    #endregion
}
