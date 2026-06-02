using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Orders.Queries;

public class GetOrderHistoryQuery : IRequest<ApiResponse<IReadOnlyList<OrderDto>>>
{
    #region Properties

    public Guid UserId { get; set; }

    #endregion
}
