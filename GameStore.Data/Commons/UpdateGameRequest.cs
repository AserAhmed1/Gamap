namespace GameStore.Data.Commons;

public class UpdateGameRequest
{
#region Properties

    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public string? CoverImageUrl { get; set; }



#endregion
}
