namespace GameStore.Data.Commons;

public class OrderDto
{
#region Properties

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderedAt { get; set; }
    public string Status { get; set; } = "Completed";
    public List<OrderItemDto> Items { get; set; } = [];



#endregion
}

public class OrderItemDto
{
#region Properties

    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public string GameTitle { get; set; } = null!;
    public decimal PriceAtPurchase { get; set; }



#endregion
}
