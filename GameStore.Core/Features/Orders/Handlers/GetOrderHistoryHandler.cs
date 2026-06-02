using AutoMapper;
using GameStore.Core.Features.Orders.Queries;
using GameStore.Core.Wrappers;
using OrderDto = GameStore.Data.Commons.OrderDto;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Orders.Handlers;

public class GetOrderHistoryHandler : IRequestHandler<GetOrderHistoryQuery, ApiResponse<IReadOnlyList<OrderDto>>>
{
#region Fields
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public GetOrderHistoryHandler(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<IReadOnlyList<OrderDto>>> Handle(GetOrderHistoryQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetOrderHistoryAsync(request.UserId, cancellationToken);
        return ApiResponse<IReadOnlyList<OrderDto>>.Success(_mapper.Map<IReadOnlyList<OrderDto>>(orders));
    }


#endregion
}
