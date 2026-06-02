using AutoMapper;
using GameStore.Core.Features.Orders.Commands;
using GameStore.Core.Wrappers;
using OrderDto = GameStore.Data.Commons.OrderDto;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Orders.Handlers;

public class BuyGameHandler : IRequestHandler<BuyGameCommand, ApiResponse<OrderDto>>
{
#region Fields
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public BuyGameHandler(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<OrderDto>> Handle(BuyGameCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderService.BuyGamesAsync(request.UserId, request.GameIds, cancellationToken);
        return ApiResponse<OrderDto>.Success(_mapper.Map<OrderDto>(order), "Purchase successful");
    }


#endregion
}
