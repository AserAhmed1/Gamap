
using GameStore.Data.Entities;

public class Order
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public decimal TotalPrice { get; set; }

    public string Status { get; set; } = "Completed";

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}