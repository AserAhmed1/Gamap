namespace GameStore.Core.Wrappers;

public class LibraryGameDto
{
    public Guid GameId { get; set; }

    public string Title { get; set; } = null!;

    public decimal Price { get; set; }

    public DateTime AcquiredAt { get; set; }
}