namespace GameStore.Data.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<LibraryItem> Library { get; set; } = [];
}