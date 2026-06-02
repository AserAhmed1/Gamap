const fs = require('fs');
const path = require('path');
const root = __dirname;
let touched = 0;
function write(rel, c) { fs.writeFileSync(path.join(root, rel), c, 'utf8'); touched++; }

function propsClass(name, props, ns = 'GameStore.Data.Commons') {
  const lines = props.map(p => `    public ${p}`).join('\n');
  return `namespace ${ns};\n\npublic class ${name}\n{\n    #region Properties\n\n${lines}\n\n    #endregion\n}\n`;
}

// Commons
write('GameStore.Data/Commons/GameDto.cs', propsClass('GameDto', [
  'Guid Id { get; set; }',
  'string Title { get; set; } = null!;',
  'decimal Price { get; set; }',
  'string Category { get; set; } = null!;'
]));

write('GameStore.Data/Commons/CreateGameRequest.cs', propsClass('CreateGameRequest', [
  'string Title { get; set; } = null!;',
  'string Description { get; set; } = null!;',
  'decimal Price { get; set; }',
  'int CategoryId { get; set; }'
]));

write('GameStore.Data/Commons/UpdateGameRequest.cs', propsClass('UpdateGameRequest', [
  'string Title { get; set; } = null!;',
  'string Description { get; set; } = null!;',
  'decimal Price { get; set; }',
  'int Stock { get; set; }',
  'int CategoryId { get; set; }',
  'string? CoverImageUrl { get; set; }'
]));

write('GameStore.Data/Commons/LoginUserRequest.cs', propsClass('LoginUserRequest', [
  'string Email { get; set; } = null!;',
  'string Username { get; set; } = null!;',
  'string Password { get; set; } = null!;'
]));

write('GameStore.Data/Commons/RegisterUserRequest.cs', propsClass('RegisterUserRequest', [
  'string Username { get; set; } = null!;',
  'string Email { get; set; } = null!;',
  'string DisplayName { get; set; } = null!;',
  'string Password { get; set; } = null!;'
]));

write('GameStore.Data/Commons/UpdateUserRequest.cs', propsClass('UpdateUserRequest', [
  'string? Username { get; set; }',
  'string? Email { get; set; }',
  'string? DisplayName { get; set; }',
  'string? AvatarUrl { get; set; }'
]));

write('GameStore.Data/Commons/UserDto.cs', propsClass('UserDto', [
  'Guid Id { get; set; }',
  'string Username { get; set; } = null!;',
  'string Email { get; set; } = null!;',
  'string DisplayName { get; set; } = null!;',
  'string? AvatarUrl { get; set; }',
  'string? Token { get; set; }'
]));

write('GameStore.Data/Commons/UserProfileDto.cs', propsClass('UserProfileDto', [
  'Guid Id { get; set; }',
  'string Username { get; set; } = null!;',
  'string Email { get; set; } = null!;',
  'string DisplayName { get; set; } = null!;',
  'string? AvatarUrl { get; set; }'
]));

write('GameStore.Data/Commons/WishlistItemRequest.cs', propsClass('WishlistItemRequest', [
  'Guid UserId { get; set; }',
  'Guid GameId { get; set; }'
]));

write('GameStore.Data/Commons/OrderDto.cs', `namespace GameStore.Data.Commons;

public class OrderDto
{
    #region Properties

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderedAt { get; set; }
    public string Status { get; set; } = "Completed";
    public List<OrderItemDto> Items { get; set; } = [];

    #endregion
}

public class OrderItemDto
{
    #region Properties

    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public string GameTitle { get; set; } = null!;
    public decimal PriceAtPurchase { get; set; }

    #endregion
}
`);

write('GameStore.Data/Commons/LibraryItemDto.cs', propsClass('LibraryItemDto', [
  'Guid GameId { get; set; }',
  'DateTime AcquiredAt { get; set; }',
  'string Title { get; set; } = null!;',
  'string Description { get; set; } = null!;',
  'string CoverImageUrl { get; set; } = null!;',
  'string Category { get; set; } = null!;',
  'string? Platform { get; set; }',
  'decimal Price { get; set; }',
  'string? MinRam { get; set; }',
  'string? MinGpu { get; set; }',
  'string? MinCpu { get; set; }',
  'string? MinOs { get; set; }',
  'string? MinStorage { get; set; }',
  'string PlayUrl { get; set; } = null!;',
  'string? DownloadUrl { get; set; }'
]));

write('GameStore.Data/Commons/LibraryGameDto.cs', propsClass('LibraryGameDto', [
  'Guid GameId { get; set; }',
  'string Title { get; set; } = null!;',
  'decimal Price { get; set; }',
  'DateTime AcquiredAt { get; set; }',
  'string Description { get; set; } = null!;',
  'string CoverImageUrl { get; set; } = null!;',
  'string Category { get; set; } = null!;',
  'string? Platform { get; set; }',
  'string? MinRam { get; set; }',
  'string? MinGpu { get; set; }',
  'string? MinCpu { get; set; }',
  'string? MinOs { get; set; }',
  'string? MinStorage { get; set; }',
  'string PlayUrl { get; set; } = null!;',
  'string? DownloadUrl { get; set; }'
]));

write('GameStore.Data/Commons/GameDetailDto.cs', propsClass('GameDetailDto', [
  'Guid Id { get; set; }',
  'string Title { get; set; } = null!;',
  'string Description { get; set; } = null!;',
  'decimal Price { get; set; }',
  'DateTime ReleaseDate { get; set; }',
  'string Category { get; set; } = string.Empty;'
]));

write('GameStore.Data/Context/AppDbContextFactory.cs', `using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameStore.Data.Context;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    #region Public Methods

    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\\\mssqllocaldb;Database=GameStoreDb;Trusted_Connection=True;TrustServerCertificate=True",
            sql => sql.MigrationsAssembly("GameStore.Infrastructure"));

        return new AppDbContext(optionsBuilder.Options);
    }

    #endregion
}
`);

write('GameStore.Infrastructure/Mapping/GameProfile.cs', `using AutoMapper;
using GameStore.Core.Features.Games.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class GameProfile : Profile
{
    public GameProfile()
    {
        #region Mapping

        CreateMap<CreateGameRequest, Game>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.ReleaseDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(_ => string.Empty))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));

        CreateMap<AddGameCommand, Game>()
            .IncludeMembers(src => src.Request);

        CreateMap<UpdateGameRequest, Game>()
            .ForAllMembers(opt => opt.Condition((_, _, srcMember) =>
                srcMember switch
                {
                    null => false,
                    string value => !string.IsNullOrWhiteSpace(value),
                    _ => true
                }));

        CreateMap<UpdateGameCommand, Game>();

        CreateMap<Game, GameDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<Game, GameDetailDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.Name));

        #endregion
    }
}
`);

write('GameStore.Infrastructure/Mapping/UserProfile.cs', `using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        #region Mapping

        CreateMap<RegisterUserRequest, User>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username.Trim()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Trim()))
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName.Trim()));

        CreateMap<RegisterUserCommand, User>()
            .IncludeMembers(src => src);

        CreateMap<UpdateUserRequest, User>()
            .ForMember(dest => dest.Username, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.Username));
                opt.MapFrom(src => src.Username!.Trim());
            })
            .ForMember(dest => dest.Email, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.Email));
                opt.MapFrom(src => src.Email!.Trim());
            })
            .ForMember(dest => dest.DisplayName, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.DisplayName));
                opt.MapFrom(src => src.DisplayName!.Trim());
            });

        CreateMap<User, UserDto>();
        CreateMap<User, UserProfileDto>();

        #endregion
    }
}
`);

write('GameStore.Infrastructure/Mapping/OrderProfile.cs', `using AutoMapper;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        #region Mapping

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.OrderedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalPrice))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.GameTitle, opt => opt.MapFrom(src => src.Game.Title))
            .ForMember(dest => dest.PriceAtPurchase, opt => opt.MapFrom(src => src.Price));

        #endregion
    }
}
`);

write('GameStore.Infrastructure/Mapping/LibraryProfile.cs', `using AutoMapper;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class LibraryProfile : Profile
{
    public LibraryProfile()
    {
        #region Mapping

        CreateMap<LibraryItem, LibraryItemDto>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Game.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Game.Description))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Game.CoverImageUrl))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Game.Category.Name))
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Game.Platform))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Game.Price))
            .ForMember(dest => dest.MinRam, opt => opt.MapFrom(src => src.Game.MinRam))
            .ForMember(dest => dest.MinGpu, opt => opt.MapFrom(src => src.Game.MinGpu))
            .ForMember(dest => dest.MinCpu, opt => opt.MapFrom(src => src.Game.MinCpu))
            .ForMember(dest => dest.MinOs, opt => opt.MapFrom(src => src.Game.MinOs))
            .ForMember(dest => dest.MinStorage, opt => opt.MapFrom(src => src.Game.MinStorage))
            .ForMember(dest => dest.PlayUrl, opt => opt.MapFrom(src => BuildStoreUrl(src.Game.Title)))
            .ForMember(dest => dest.DownloadUrl, opt => opt.MapFrom(_ => (string?)null));

        CreateMap<LibraryItem, LibraryGameDto>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Game.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Game.Description))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Game.CoverImageUrl))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Game.Category.Name))
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Game.Platform))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Game.Price))
            .ForMember(dest => dest.MinRam, opt => opt.MapFrom(src => src.Game.MinRam))
            .ForMember(dest => dest.MinGpu, opt => opt.MapFrom(src => src.Game.MinGpu))
            .ForMember(dest => dest.MinCpu, opt => opt.MapFrom(src => src.Game.MinCpu))
            .ForMember(dest => dest.MinOs, opt => opt.MapFrom(src => src.Game.MinOs))
            .ForMember(dest => dest.MinStorage, opt => opt.MapFrom(src => src.Game.MinStorage))
            .ForMember(dest => dest.PlayUrl, opt => opt.MapFrom(src => BuildStoreUrl(src.Game.Title)))
            .ForMember(dest => dest.DownloadUrl, opt => opt.MapFrom(_ => (string?)null));

        #endregion
    }

    private static string BuildStoreUrl(string title) =>
        $"/store/{Uri.EscapeDataString(title.ToLowerInvariant().Replace(' ', '-'))}";
}
`);

write('GameStore.Infrastructure/Seeding/DataSeeder.cs', `using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;

namespace GameStore.Infrastructure.Seeding;

public static class DataSeeder
{
    #region Seed

    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any()) return;

        var categories = new[]
        {
            new Category { Name = "RPG" },
            new Category { Name = "FPS" },
            new Category { Name = "Platformer" },
            new Category { Name = "Strategy" },
        };
        db.Categories.AddRange(categories);
        db.SaveChanges();

        var rpg = db.Categories.First(c => c.Name == "RPG");
        var fps = db.Categories.First(c => c.Name == "FPS");
        var platformer = db.Categories.First(c => c.Name == "Platformer");
        var strategy = db.Categories.First(c => c.Name == "Strategy");

        var games = new[]
        {
            new Game { Id = Guid.NewGuid(), Title = "Hollow Knight", Price = 14.99m, Stock = 100, CategoryId = rpg.Id, ReleaseDate = new DateTime(2017, 2, 24), Description = "A challenging action-adventure.", CoverImageUrl = "https://example.com/hollowknight.jpg", IsActive = true },
            new Game { Id = Guid.NewGuid(), Title = "Celeste", Price = 19.99m, Stock = 100, CategoryId = platformer.Id, ReleaseDate = new DateTime(2018, 1, 25), Description = "Help Madeline survive her journey.", CoverImageUrl = "https://example.com/celeste.jpg", IsActive = true },
            new Game { Id = Guid.NewGuid(), Title = "Hades", Price = 24.99m, Stock = 100, CategoryId = rpg.Id, ReleaseDate = new DateTime(2020, 9, 17), Description = "Defy the god of the dead.", CoverImageUrl = "https://example.com/hades.jpg", IsActive = true },
            new Game { Id = Guid.NewGuid(), Title = "Counter-Strike 2", Price = 0m, Stock = 100, CategoryId = fps.Id, ReleaseDate = new DateTime(2023, 9, 27), Description = "Tactical shooter.", CoverImageUrl = "https://example.com/cs2.jpg", IsActive = true },
            new Game { Id = Guid.NewGuid(), Title = "Civilization VI", Price = 29.99m, Stock = 100, CategoryId = strategy.Id, ReleaseDate = new DateTime(2016, 10, 21), Description = "Build an empire.", CoverImageUrl = "https://example.com/civ6.jpg", IsActive = true },
        };
        db.Games.AddRange(games);

        var users = new[]
        {
            new User { Id = Guid.NewGuid(), Username = "devuser1", Email = "dev1@gamestore.com", DisplayName = "Dev User 1", CreatedAt = DateTime.UtcNow },
            new User { Id = Guid.NewGuid(), Username = "devuser2", Email = "dev2@gamestore.com", DisplayName = "Dev User 2", CreatedAt = DateTime.UtcNow },
        };
        db.Users.AddRange(users);
        db.SaveChanges();
    }

    #endregion
}
`);

write('GameStore.Core/Wrappers/GameDetailDto.cs', propsClass('GameDetailDto', [
  'Guid Id { get; set; }',
  'string Title { get; set; } = null!;',
  'string Description { get; set; } = null!;',
  'decimal Price { get; set; }',
  'DateTime ReleaseDate { get; set; }',
  'string Category { get; set; } = string.Empty;'
], 'GameStore.Core.Wrappers'));

write('GameStore.Core/Wrappers/PaginationRequest.cs', propsClass('PaginationRequest', [
  'int Page { get; set; } = 1;',
  'int PageSize { get; set; } = 10;'
], 'GameStore.Core.Wrappers'));

write('GameStore.Core/Features/Games/Queries/GetGamesQuery.cs', `using GameStore.Core.Wrappers;

namespace GameStore.Core.Features.Games.Queries;

public class GetGamesQuery : PaginationRequest
{
    #region Properties

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    #endregion
}
`);

write('GameStore.Core/Features/Games/Commands/AddGameCommand.cs', `using GameStore.Data.Commons;

namespace GameStore.Core.Features.Games.Commands;

public class AddGameCommand
{
    #region Properties

    public CreateGameRequest Request { get; set; } = null!;

    #endregion
}
`);

write('GameStore.Core/Features/Games/Commands/DeleteGameCommand.cs', `namespace GameStore.Core.Features.Games.Commands;

public class DeleteGameCommand
{
    #region Properties

    public Guid Id { get; set; }

    #endregion
}
`);

write('GameStore.Core/Features/Games/Commands/UpdateGameCommand.cs', `namespace GameStore.Core.Features.Games.Commands;

public class UpdateGameCommand
{
    #region Properties

    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }

    #endregion
}
`);

write('GameStore.Core/Features/Games/Validators/CreateGameValidators.cs', `using FluentValidation;
using GameStore.Data.Commons;

namespace GameStore.Core.Features.Games.Validators;

public class CreateGameValidator : AbstractValidator<CreateGameRequest>
{
    #region Constructor

    public CreateGameValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.CategoryId).GreaterThan(0);
    }

    #endregion
}
`);

// Fix Core commands/queries with broken regions - skip GetGamesQuery (uses PaginationRequest base)

console.log(`fix_solution3 wrote ${touched} files`);
