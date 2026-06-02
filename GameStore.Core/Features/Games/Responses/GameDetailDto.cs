namespace GameStore.Core.Features.Games.Responses
{
    public class GameDetailDto
    {
#region Properties
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string CoverImageUrl { get; set; } = null!;
        public string Category { get; set; } = string.Empty;

        public string? Platform { get; set; }
        public string? VideoUrl { get; set; }
        public string? MinOs { get; set; }
        public string? MinCpu { get; set; }
        public string? MinRam { get; set; }
        public string? MinGpu { get; set; }
        public string? MinStorage { get; set; }

        public string? RecOs { get; set; }
        public string? RecCpu { get; set; }
        public string? RecRam { get; set; }
        public string? RecGpu { get; set; }
        public string? RecStorage { get; set; }





}
#endregion
}
