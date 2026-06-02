
namespace GameStore.Core.Features.Orders.Responses;

public class OrderDto
{
#region Properties
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime OrderedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();





#endregion
}
public class OrderItemDto
{
#region Properties
    public Guid GameId { get; set; }
    public string GameTitle { get; set; } = string.Empty;
    public decimal PriceAtPurchase { get; set; }   





#endregion
}
