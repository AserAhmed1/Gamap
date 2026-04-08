
namespace GameStore.Core.Wrappers;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime OrderedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public Guid GameId { get; set; }
    public string GameTitle { get; set; } = string.Empty;
    public decimal PriceAtPurchase { get; set; }   // ← make sure this exists
}