using GameStore.Core.Features.Orders.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Orders.Handlers;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, ApiResponse<Guid>>
{
#region Fields
    private readonly IOrderService _orderService;

#endregion
#region Constructor

    public CreateOrderHandler(IOrderService orderService) => _orderService = orderService;

#endregion
#region Handle

    public async Task<ApiResponse<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var id = await _orderService.CreateOrderAsync(request.UserId, request.GameIds, cancellationToken);
        return ApiResponse<Guid>.Success(id, "Order created successfully");
    }


#endregion
}
