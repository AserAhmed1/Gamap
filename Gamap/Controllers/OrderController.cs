using GameStore.Core.Features.Orders.Commands;
using GameStore.Core.Features.Orders.Queries;
using GameStore.Core.Wrappers;
using GameStore.Service.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly BuyGameHandler _buyGameHandler;

        public OrdersController(BuyGameHandler buyGameHandler)
        {
            _buyGameHandler = buyGameHandler;
        }

        [HttpPost("buy")]
        public async Task<IActionResult> BuyGame([FromBody] BuyGameCommand command)
        {
            try
            {
                var order = await _buyGameHandler.Handle(command);
                return Ok(ApiResponse<OrderDto>.Success(order, "Purchase successful!"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }
        [HttpGet("history")]
        public async Task<IActionResult> GetOrderHistory(
            [FromQuery] Guid userId,
            [FromServices] GetOrderHistoryHandler handler)
        {
            var orders = await handler.Handle(new GetOrderHistoryQuery { UserId = userId });
            return Ok(ApiResponse<List<OrderDto>>.Success(orders, "Orders retrieved."));
        }
    }
}