const fs = require('fs');
const path = require('path');

const root = __dirname;
let touched = 0;

function write(rel, content) {
  const full = path.join(root, rel);
  fs.mkdirSync(path.dirname(full), { recursive: true });
  fs.writeFileSync(full, content, 'utf8');
  touched++;
}

function read(rel) {
  return fs.readFileSync(path.join(root, rel), 'utf8');
}

// --- Entities ---
write('GameStore.Data/Entities/User.cs', `namespace GameStore.Data.Entities;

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
`);

write('GameStore.Data/Entities/Game.cs', `namespace GameStore.Data.Entities;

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
`);

write('GameStore.Data/Entities/Category.cs', `namespace GameStore.Data.Entities;

public class Category
{
    #region Properties

    public int Id { get; set; }
    public string Name { get; set; } = null!;

    #endregion

    #region Navigation Properties

    public ICollection<Game> Games { get; set; } = [];

    #endregion
}
`);

write('GameStore.Data/Entities/Order.cs', `namespace GameStore.Data.Entities;

public class Order
{
    #region Properties

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Completed";

    #endregion

    #region Navigation Properties

    public User User { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = [];

    #endregion
}
`);

write('GameStore.Data/Entities/OrderItem.cs', `namespace GameStore.Data.Entities;

public class OrderItem
{
    #region Properties

    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid GameId { get; set; }
    public decimal Price { get; set; }

    #endregion

    #region Navigation Properties

    public Order Order { get; set; } = null!;
    public Game Game { get; set; } = null!;

    #endregion
}
`);

write('GameStore.Data/Entities/LibraryItem.cs', `namespace GameStore.Data.Entities;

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
`);

write('GameStore.Data/Entities/WishlistItem.cs', `namespace GameStore.Data.Entities;

public class WishlistItem
{
    #region Properties

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid GameId { get; set; }
    public DateTime CreatedAt { get; set; }

    #endregion

    #region Navigation Properties

    public User User { get; set; } = null!;
    public Game Game { get; set; } = null!;

    #endregion
}
`);

// --- Services ---
write('GameStore.Service/Implementations/GameService.cs', `using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class GameService : IGameService
{
    #region Fields

    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;

    #endregion

    #region Constructor

    public GameService(IGameRepository gameRepository, IUnitOfWork unitOfWork)
    {
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
    }

    #endregion

    #region Public Methods

    public Task<(IReadOnlyList<Game> Items, int TotalCount)> SearchGamesAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return _gameRepository.SearchAsync(search, categoryId, minPrice, maxPrice, page, pageSize, cancellationToken);
    }

    public Task<Game?> GetGameDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _gameRepository.GetDetailsByIdAsync(id, cancellationToken);
    }

    public async Task<Guid> AddGameAsync(Game game, CancellationToken cancellationToken = default)
    {
        ValidateGame(game);
        var gameId = await _gameRepository.AddAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return gameId;
    }

    public async Task<bool> UpdateGameAsync(Game game, CancellationToken cancellationToken = default)
    {
        ValidateGame(game);
        var updated = await _gameRepository.UpdateAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return updated;
    }

    public async Task<bool> DeleteGameAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await _gameRepository.SoftDeleteAsync(id, cancellationToken);
        if (deleted)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return deleted;
    }

    public async Task DecrementStockAsync(Guid gameId, int quantity, CancellationToken cancellationToken = default)
    {
        await _gameRepository.DecrementStockAsync(gameId, quantity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Private Methods

    private static void ValidateGame(Game game)
    {
        if (string.IsNullOrWhiteSpace(game.Title))
            throw new ValidationException("Game title is required");

        if (game.Price < 0)
            throw new ValidationException("Game price cannot be negative");

        if (game.Stock < 0)
            throw new ValidationException("Game stock cannot be negative");
    }

    #endregion
}
`);

write('GameStore.Service/Implementations/UserService.cs', `using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class UserService : IUserService
{
    #region Fields

    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    #endregion

    #region Constructor

    public UserService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    #endregion

    #region Public Methods

    public Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _userRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<(User User, string Token)> LoginAsync(string email, string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || !string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid credentials");

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            throw new UnauthorizedAccessException("Account has no password set. Please reset your password.");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");

        var token = _tokenService.GenerateToken(user);
        return (user, token);
    }

    public async Task<Guid> RegisterAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByEmailAsync(user.Email, null, cancellationToken))
            throw new ConflictException("Email already exists");

        if (await _userRepository.ExistsByUsernameAsync(user.Username, null, cancellationToken))
            throw new ConflictException("Username already exists");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var userId = await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return userId;
    }

    public async Task<bool> UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByEmailAsync(user.Email, user.Id, cancellationToken))
            throw new ConflictException("Email already exists");

        if (await _userRepository.ExistsByUsernameAsync(user.Username, user.Id, cancellationToken))
            throw new ConflictException("Username already exists");

        var updated = await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return updated;
    }

    public async Task ResetPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || !string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid account details");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _userRepository.UpdatePasswordAsync(user.Id, passwordHash, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
`);

write('GameStore.Service/Implementations/OrderService.cs', `using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class OrderService : IOrderService
{
    #region Fields

    private readonly IOrderRepository _orderRepository;
    private readonly IGameRepository _gameRepository;
    private readonly ILibraryRepository _libraryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    #endregion

    #region Constructor

    public OrderService(
        IOrderRepository orderRepository,
        IGameRepository gameRepository,
        ILibraryRepository libraryRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _gameRepository = gameRepository;
        _libraryRepository = libraryRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    #endregion

    #region Public Methods

    public async Task<Order> BuyGamesAsync(Guid userId, IEnumerable<Guid> gameIds, CancellationToken cancellationToken = default)
    {
        var requestedGameIds = gameIds.Distinct().ToList();
        if (!requestedGameIds.Any())
            throw new ValidationException("No games selected");

        var userExists = await _userRepository.ExistsAsync(userId, cancellationToken);
        if (!userExists)
            throw new NotFoundException("User not found");

        var games = await _gameRepository.GetActiveByIdsAsync(requestedGameIds, cancellationToken);
        var foundGameIds = games.Select(g => g.Id).ToHashSet();
        var missingGameIds = requestedGameIds.Where(id => !foundGameIds.Contains(id)).ToList();
        if (missingGameIds.Any())
            throw new NotFoundException("One or more selected games do not exist");

        var outOfStockGame = games.FirstOrDefault(g => g.Stock <= 0);
        if (outOfStockGame is not null)
            throw new ConflictException($"Game '{outOfStockGame.Title}' is out of stock");

        var ownedGameIds = await _libraryRepository.GetOwnedGameIdsAsync(userId, cancellationToken);
        var gamesToBuy = games.Where(g => !ownedGameIds.Contains(g.Id)).ToList();

        if (!gamesToBuy.Any())
            throw new ConflictException("All selected games are already owned");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending",
            TotalPrice = gamesToBuy.Sum(g => g.Price),
            OrderItems = gamesToBuy.Select(g => new OrderItem
            {
                Id = Guid.NewGuid(),
                GameId = g.Id,
                Price = g.Price
            }).ToList()
        };

        await _orderRepository.AddAsync(order, cancellationToken);

        foreach (var game in gamesToBuy)
        {
            await _gameRepository.DecrementStockAsync(game.Id, 1, cancellationToken);
            await _libraryRepository.AddAsync(new LibraryItem
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                GameId = game.Id,
                AcquiredAt = DateTime.UtcNow
            }, cancellationToken);
        }

        order.Status = "Completed";
        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var persistedOrder = await _orderRepository.GetByIdAsync(order.Id, cancellationToken);
        return persistedOrder ?? order;
    }

    public async Task<Guid> CreateOrderAsync(Guid userId, IEnumerable<Guid> gameIds, CancellationToken cancellationToken = default)
    {
        var order = await BuyGamesAsync(userId, gameIds, cancellationToken);
        return order.Id;
    }

    public Task<IReadOnlyList<Order>> GetOrderHistoryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _orderRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task UpdateOrderStatusAsync(Guid orderId, string nextStatus, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            throw new NotFoundException("Order not found");

        if (!string.Equals(order.Status, "Pending", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(nextStatus, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException($"Invalid order status transition from {order.Status} to {nextStatus}");
        }

        order.Status = "Completed";
        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
`);

write('GameStore.Service/Implementations/LibraryService.cs', `using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class LibraryService : ILibraryService
{
    #region Fields

    private readonly ILibraryRepository _libraryRepository;
    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;

    #endregion

    #region Constructor

    public LibraryService(
        ILibraryRepository libraryRepository,
        IGameRepository gameRepository,
        IUnitOfWork unitOfWork)
    {
        _libraryRepository = libraryRepository;
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
    }

    #endregion

    #region Public Methods

    public Task<IReadOnlyList<LibraryItem>> GetUserLibraryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _libraryRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public Task<IReadOnlyList<Guid>> GetOwnedGameIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _libraryRepository.GetOwnedGameIdsAsync(userId, cancellationToken);
    }

    public async Task AddToLibraryAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        if (await _libraryRepository.ExistsAsync(userId, gameId, cancellationToken))
            throw new ConflictException("User already owns this game");

        var game = await _gameRepository.GetActiveByIdAsync(gameId, cancellationToken);
        if (game is null)
            throw new NotFoundException("Game not found");

        await _libraryRepository.AddAsync(new LibraryItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            GameId = gameId,
            AcquiredAt = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
`);

write('GameStore.Service/Implementations/WishlistService.cs', `using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class WishlistService : IWishlistService
{
    #region Fields

    private readonly IWishlistRepository _wishlistRepository;
    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;

    #endregion

    #region Constructor

    public WishlistService(
        IWishlistRepository wishlistRepository,
        IGameRepository gameRepository,
        IUnitOfWork unitOfWork)
    {
        _wishlistRepository = wishlistRepository;
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
    }

    #endregion

    #region Public Methods

    public Task<IReadOnlyList<WishlistItem>> GetUserWishlistAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _wishlistRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task<bool> AddToWishlistAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        if (await _wishlistRepository.ExistsAsync(userId, gameId, cancellationToken))
            return true;

        var game = await _gameRepository.GetActiveByIdAsync(gameId, cancellationToken);
        if (game is null) return false;

        await _wishlistRepository.AddAsync(new WishlistItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            GameId = gameId,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RemoveFromWishlistAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        await _wishlistRepository.RemoveAsync(userId, gameId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion
}
`);

write('GameStore.Service/Implementations/TokenService.cs', `using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameStore.Data.Entities;
using GameStore.Service.Abstracts;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GameStore.Service.Implementations;

public class TokenService : ITokenService
{
    #region Fields

    private readonly IConfiguration _configuration;

    #endregion

    #region Constructor

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    #endregion

    #region Public Methods

    public string GenerateToken(User user)
    {
        var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is not configured.");
        var issuer = _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured.");
        var audience = _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT audience is not configured.");

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    #endregion
}
`);

// --- Repositories ---
write('GameStore.Infrastructure/Repositories/GameRepository.cs', `using GameStore.Core.Exceptions;
using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GameRepository(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public async Task<(IReadOnlyList<Game> Items, int TotalCount)> SearchAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Games
            .Where(g => g.IsActive)
            .Include(g => g.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(g => g.Title.ToLower().Contains(search.ToLower()));

        if (categoryId.HasValue)
            query = query.Where(g => g.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(g => g.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(g => g.Price <= maxPrice.Value);

        var safePage = page <= 0 ? 1 : page;
        var safePageSize = pageSize <= 0 ? 10 : pageSize;

        if (safePage != page)
            LogInvalidValue(nameof(page), page, safePage);

        if (safePageSize != pageSize)
            LogInvalidValue(nameof(pageSize), pageSize, safePageSize);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Game?> GetDetailsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Games
            .Include(g => g.Category)
            .FirstOrDefaultAsync(g => g.Id == id && g.IsActive, cancellationToken);

    public Task<Game?> GetByIdAsync(Guid gameId, CancellationToken cancellationToken = default) =>
        _db.Games.FirstOrDefaultAsync(g => g.Id == gameId, cancellationToken);

    public Task<Game?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Games.FirstOrDefaultAsync(g => g.Id == id && g.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Game>> GetActiveByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _db.Games
            .Where(g => ids.Contains(g.Id) && g.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var game = await GetActiveByIdAsync(id, cancellationToken);
        if (game is null)
            return false;

        game.IsActive = false;
        return true;
    }

    public async Task<Guid> AddAsync(Game game, CancellationToken cancellationToken = default)
    {
        await _db.Games.AddAsync(game, cancellationToken);
        return game.Id;
    }

    public Task<bool> UpdateAsync(Game game, CancellationToken cancellationToken = default)
    {
        _db.Games.Update(game);
        return Task.FromResult(true);
    }

    public async Task DecrementStockAsync(Guid gameId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
            throw new ValidationException("Quantity must be greater than zero.");

        var game = await GetActiveByIdAsync(gameId, cancellationToken);
        if (game is null)
            throw new NotFoundException("Game not found");

        if (game.Stock - quantity < 0)
            throw new ConflictException($"Game '{game.Title}' is out of stock");

        game.Stock -= quantity;
    }

    #endregion

    #region Private Methods

    private static void LogInvalidValue(string name, int invalidValue, int correctedValue)
    {
        if (!IsDevelopment())
            return;

        System.Diagnostics.Trace.TraceWarning(
            "Invalid pagination value received for {0}: {1}. Corrected to {2}.",
            name,
            invalidValue,
            correctedValue);
    }

    private static bool IsDevelopment() =>
        string.Equals(
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"),
            "Development",
            StringComparison.OrdinalIgnoreCase);

    #endregion
}
`);

write('GameStore.Infrastructure/Repositories/UserRepository.cs', `using GameStore.Core.Exceptions;
using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByCredentialsAsync(string email, string username, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Username == username, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(u => u.Id == id, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(u => u.Email == email && (!excludeUserId.HasValue || u.Id != excludeUserId.Value), cancellationToken);

    public Task<bool> ExistsByUsernameAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(u => u.Username == username && (!excludeUserId.HasValue || u.Id != excludeUserId.Value), cancellationToken);

    public async Task<Guid> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _db.Users.AddAsync(user, cancellationToken);
        return user.Id;
    }

    public Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _db.Users.Update(user);
        return Task.FromResult(true);
    }

    public async Task UpdatePasswordAsync(Guid userId, string passwordHash, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            throw new NotFoundException("User not found");

        user.PasswordHash = passwordHash;
    }

    #endregion
}
`);

write('GameStore.Infrastructure/Repositories/OrderRepository.cs', `using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public OrderRepository(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public async Task<Guid> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _db.Orders.AddAsync(order, cancellationToken);
        return order.Id;
    }

    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Game)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Game)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(order).State == EntityState.Detached)
            _db.Orders.Update(order);

        return Task.CompletedTask;
    }

    #endregion
}
`);

write('GameStore.Infrastructure/Repositories/LibraryRepository.cs', `using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class LibraryRepository : ILibraryRepository
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public LibraryRepository(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<LibraryItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.LibraryItems
            .Where(li => li.UserId == userId)
            .Include(li => li.Game)
            .ThenInclude(g => g.Category)
            .OrderByDescending(li => li.AcquiredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetOwnedGameIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.LibraryItems
            .Where(li => li.UserId == userId)
            .Select(li => li.GameId)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        return _db.LibraryItems.AnyAsync(li => li.UserId == userId && li.GameId == gameId, cancellationToken);
    }

    public async Task AddAsync(LibraryItem entry, CancellationToken cancellationToken = default)
    {
        await _db.LibraryItems.AddAsync(entry, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<LibraryItem> items, CancellationToken cancellationToken = default)
    {
        await _db.LibraryItems.AddRangeAsync(items, cancellationToken);
    }

    #endregion
}
`);

write('GameStore.Infrastructure/Repositories/WishlistRepository.cs', `using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class WishlistRepository : IWishlistRepository
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public WishlistRepository(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.WishlistItems
            .Where(w => w.UserId == userId)
            .Include(w => w.Game)
            .ThenInclude(g => g.Category)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _db.WishlistItems
            .AnyAsync(w => w.UserId == userId && w.GameId == gameId, cancellationToken);
    }

    public async Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default)
    {
        await _db.WishlistItems.AddAsync(item, cancellationToken);
    }

    public async Task RemoveAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        var item = await _db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.GameId == gameId, cancellationToken);

        if (item != null)
        {
            _db.WishlistItems.Remove(item);
        }
    }

    #endregion
}
`);

write('GameStore.Infrastructure/UnitOfWork.cs', `using GameStore.Infrastructure.Context;
using GameStore.Infrastructure.Abstracts;

namespace GameStore.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public UnitOfWork(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
`);

// Core handlers helper
function coreHandler(rel, content) { write(rel, content); }

const handlers = [
  ['GameStore.Core/Features/Games/Handlers/AddGameHandler.cs', `using AutoMapper;
using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Entities;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class AddGameHandler : IRequestHandler<AddGameCommand, ApiResponse<Guid>>
{
    #region Fields

    private readonly IGameService _gameService;
    private readonly IMapper _mapper;

    #endregion

    #region Constructor

    public AddGameHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }

    #endregion

    #region Handle

    public async Task<ApiResponse<Guid>> Handle(AddGameCommand request, CancellationToken cancellationToken)
    {
        var game = _mapper.Map<Game>(request);
        var id = await _gameService.AddGameAsync(game, cancellationToken);
        return ApiResponse<Guid>.Success(id, "Game added successfully");
    }

    #endregion
}
`],
  ['GameStore.Core/Features/Games/Handlers/GetGamesHandler.cs', `using AutoMapper;
using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class GetGamesHandler : IRequestHandler<GetGamesQuery, ApiResponse<PaginatedResult<GameDto>>>
{
    #region Fields

    private readonly IGameService _gameService;
    private readonly IMapper _mapper;

    #endregion

    #region Constructor

    public GetGamesHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }

    #endregion

    #region Handle

    public async Task<ApiResponse<PaginatedResult<GameDto>>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _gameService.SearchGamesAsync(
            request.Search,
            request.CategoryId,
            request.MinPrice,
            request.MaxPrice,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<GameDto>>(items);
        var result = new PaginatedResult<GameDto>
        {
            Items = dtos.ToList(),
            TotalCount = totalCount,
            CurrentPage = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)Math.Max(request.PageSize, 1))
        };

        return ApiResponse<PaginatedResult<GameDto>>.Success(result);
    }

    #endregion
}
`],
];

handlers.forEach(([rel, content]) => coreHandler(rel, content));

console.log(`Wrote ${touched} files total`);
