using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;

namespace GameStore.Infrastructure.Seeding;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any()) return;

        // 1. Save categories first to get auto-generated IDs
        var categories = new[]
        {
            new Category { Name = "RPG" },
            new Category { Name = "FPS" },
            new Category { Name = "Platformer" },
            new Category { Name = "Strategy" },
        };
        db.Categories.AddRange(categories);
        db.SaveChanges();

        // 2. Get real IDs from DB
        var rpg = db.Categories.First(c => c.Name == "RPG");
        var fps = db.Categories.First(c => c.Name == "FPS");
        var platformer = db.Categories.First(c => c.Name == "Platformer");
        var strategy = db.Categories.First(c => c.Name == "Strategy");

        // 3. Seed games using real category IDs
        var games = new[]
        {
            new Game
            {
                Id = Guid.NewGuid(),
                Title = "Hollow Knight",
                Price = 14.99m,
                CategoryId = rpg.Id,
                ReleaseDate = new DateTime(2017, 2, 24),
                Description = "A challenging action-adventure through a vast underground kingdom.",
                CoverImageUrl = "https://example.com/hollowknight.jpg",
                IsActive = true
            },
            new Game
            {
                Id = Guid.NewGuid(),
                Title = "Celeste",
                Price = 19.99m,
                CategoryId = platformer.Id,
                ReleaseDate = new DateTime(2018, 1, 25),
                Description = "Help Madeline survive her journey to the top of Celeste Mountain.",
                CoverImageUrl = "https://example.com/celeste.jpg",
                IsActive = true
            },
            new Game
            {
                Id = Guid.NewGuid(),
                Title = "Hades",
                Price = 24.99m,
                CategoryId = rpg.Id,
                ReleaseDate = new DateTime(2020, 9, 17),
                Description = "Defy the god of the dead as you hack and slash your way out of the Underworld.",
                CoverImageUrl = "https://example.com/hades.jpg",
                IsActive = true
            },
            new Game
            {
                Id = Guid.NewGuid(),
                Title = "Counter-Strike 2",
                Price = 0m,
                CategoryId = fps.Id,
                ReleaseDate = new DateTime(2023, 9, 27),
                Description = "The next evolution of the world's most popular tactical shooter.",
                CoverImageUrl = "https://example.com/cs2.jpg",
                IsActive = true
            },
            new Game
            {
                Id = Guid.NewGuid(),
                Title = "Civilization VI",
                Price = 29.99m,
                CategoryId = strategy.Id,
                ReleaseDate = new DateTime(2016, 10, 21),
                Description = "Build an empire to stand the test of time.",
                CoverImageUrl = "https://example.com/civ6.jpg",
                IsActive = true
            },
        };
        db.Games.AddRange(games);

        // 4. Seed users
        var users = new[]
        {
            new User
            {
                Id = Guid.NewGuid(),
                Username = "devuser1",
                Email = "dev1@gamestore.com",
                DisplayName = "Dev User 1",
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "devuser2",
                Email = "dev2@gamestore.com",
                DisplayName = "Dev User 2",
                CreatedAt = DateTime.UtcNow
            },
        };
        db.Users.AddRange(users);

        db.SaveChanges();
    }
}