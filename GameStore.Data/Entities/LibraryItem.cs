namespace GameStore.Data.Entities;

public class LibraryItem
{
#region Properties

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid GameId { get; set; }
    public DateTime AcquiredAt { get; set; }

#endregion
#region Navigation Properties




    public User User { get; set; } = null!;
    public Game Game { get; set; } = null!;



#endregion
}
