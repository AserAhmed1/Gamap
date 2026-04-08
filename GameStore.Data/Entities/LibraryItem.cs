namespace GameStore.Data.Entities;

public class LibraryItem
{
    public Guid Id { get; set; }    // ← must be Guid
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid GameId { get; set; }
    public Game Game { get; set; } = null!;
    public DateTime AcquiredAt { get; set; }
}