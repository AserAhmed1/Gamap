namespace GameStore.Data.Commons;

public class GameDetailDto
{
#region Properties

    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Category { get; set; } = string.Empty;



#endregion
}
