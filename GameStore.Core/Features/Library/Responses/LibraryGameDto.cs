namespace GameStore.Core.Features.Library.Responses;
public class LibraryGameDto
{
#region Properties
    public Guid GameId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Category { get; set; }
    public string? Platform { get; set; }
    public decimal Price { get; set; }
    public DateTime AcquiredAt { get; set; }
    public string? MinRam { get; set; }
    public string? MinGpu { get; set; }
    public string? MinCpu { get; set; }
    public string? MinOs { get; set; }
    public string? MinStorage { get; set; }

    public string? PlayUrl { get; set; }
    public string? DownloadUrl { get; set; }





#endregion
}
