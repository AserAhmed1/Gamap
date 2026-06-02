namespace GameStore.Data.Entities;

public class User
{
#region Properties

    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public string? PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; }

#endregion
#region Navigation Properties




    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<LibraryItem> Library { get; set; } = [];
    public ICollection<WishlistItem> Wishlist { get; set; } = [];



#endregion
}
