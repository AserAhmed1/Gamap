namespace GameStore.Data.Commons;

public class GameDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public decimal Price { get; set; }
    public string Category { get; set; } = null!;
}