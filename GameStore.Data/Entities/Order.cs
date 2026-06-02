namespace GameStore.Data.Entities;

public class Order
{
#region Properties

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Completed";

#endregion
#region Navigation Properties




    public User User { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = [];



#endregion
}
