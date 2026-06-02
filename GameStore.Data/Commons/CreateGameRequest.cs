namespace GameStore.Data.Commons;

public class CreateGameRequest
{
#region Properties

    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }



#endregion
}
