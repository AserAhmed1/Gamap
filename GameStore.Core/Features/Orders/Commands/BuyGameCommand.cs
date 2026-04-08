namespace GameStore.Core.Features.Orders.Commands;

public class BuyGameCommand
{
    public Guid UserId { get; set; }
    public List<Guid> GameIds { get; set; } = new();
}