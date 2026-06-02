using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Orders.Commands;

public class CreateOrderCommand : IRequest<ApiResponse<Guid>>
{
    #region Properties

    public Guid UserId { get; set; }
    public List<Guid> GameIds { get; set; } = [];

    #endregion
}
