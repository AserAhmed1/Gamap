

namespace GameStore.Data.Entities
{

    public class Game
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string CoverImageUrl { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        // FK
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Navigation
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public ICollection<LibraryItem> LibraryItems { get; set; } = [];
    }

}
