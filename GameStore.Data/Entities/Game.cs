namespace GameStore.Data.Entities;

public class Game
{
#region Properties

    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string CoverImageUrl { get; set; } = null!;
    public bool IsActive { get; set; } = true;

#endregion
#region Platform and Media




    public string? Platform { get; set; }
    public string? VideoUrl { get; set; }

#endregion
#region Minimum Requirements




    public string? MinOs { get; set; }
    public string? MinCpu { get; set; }
    public string? MinRam { get; set; }
    public string? MinGpu { get; set; }
    public string? MinStorage { get; set; }

#endregion
#region Recommended Requirements




    public string? RecOs { get; set; }
    public string? RecCpu { get; set; }
    public string? RecRam { get; set; }
    public string? RecGpu { get; set; }
    public string? RecStorage { get; set; }

#endregion
#region Foreign Keys




    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

#endregion
#region Navigation Properties




    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public ICollection<LibraryItem> LibraryItems { get; set; } = [];
    public ICollection<WishlistItem> WishlistItems { get; set; } = [];



#endregion
}
