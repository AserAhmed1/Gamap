using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Orders.Commands;

public class BuyGameCommand : IRequest<ApiResponse<OrderDto>>
{
    #region Properties

    public Guid UserId { get; set; }
    public List<Guid> GameIds { get; set; } = [];

    #endregion
}
