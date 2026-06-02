namespace GameStore.Core.Features.Library.Commands;

public class CreateOrderCommand
{
    #region Properties

    public Guid UserId { get; set; }
    public List<Guid> GameIds { get; set; } = [];

    #endregion
}
