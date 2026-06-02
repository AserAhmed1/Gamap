const fs = require('fs');
const path = require('path');
const root = __dirname;
function w(rel, c) { fs.writeFileSync(path.join(root, rel), c); }

w('GameStore.Service/Implementations/DeleteGameHandler.cs', `using GameStore.Core.Features.Games.Commands;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class DeleteGameHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public DeleteGameHandler(AppDbContext db)
    {
        _db = db;
    }

    #endregion

    #region Public Methods

    public async Task<bool> Handle(DeleteGameCommand command)
    {
        var game = await _db.Games.FirstOrDefaultAsync(g => g.Id == command.Id && g.IsActive);
        if (game == null)
            return false;

        game.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/AddGameHandler.cs', `using FluentValidation;
using GameStore.Core.Features.Games.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;

namespace GameStore.Service.Implementations;

public sealed class AddGameHandler
{
    #region Fields

    private readonly AppDbContext _db;
    private readonly IValidator<CreateGameRequest> _validator;

    #endregion

    #region Constructor

    public AddGameHandler(AppDbContext db, IValidator<CreateGameRequest> validator)
    {
        _db = db;
        _validator = validator;
    }

    #endregion

    #region Public Methods

    public async Task<Guid> Handle(AddGameCommand command)
    {
        await _validator.ValidateAndThrowAsync(command.Request);

        var game = new Game
        {
            Id = Guid.NewGuid(),
            Title = command.Request.Title,
            Description = command.Request.Description,
            Price = command.Request.Price,
            CategoryId = command.Request.CategoryId,
            ReleaseDate = DateTime.UtcNow,
            CoverImageUrl = string.Empty,
            IsActive = true
        };

        _db.Games.Add(game);
        await _db.SaveChangesAsync();
        return game.Id;
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/UpdateGameHandler.cs', `using FluentValidation;
using GameStore.Core.Features.Games.Commands;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class UpdateGameHandler
{
    #region Fields

    private readonly AppDbContext _db;
    private readonly IValidator<UpdateGameCommand> _validator;

    #endregion

    #region Constructor

    public UpdateGameHandler(AppDbContext db, IValidator<UpdateGameCommand> validator)
    {
        _db = db;
        _validator = validator;
    }

    #endregion

    #region Public Methods

    public async Task<bool> Handle(UpdateGameCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var game = await _db.Games.FirstOrDefaultAsync(g => g.Id == command.Id && g.IsActive);
        if (game == null)
            return false;

        game.Title = command.Title;
        game.Description = command.Description;
        game.Price = command.Price;
        game.CategoryId = command.CategoryId;

        await _db.SaveChangesAsync();
        return true;
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/GetGamesHandler.cs', `using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetGamesHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetGamesHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<PaginatedResult<GameDto>> Handle(GetGamesQuery query)
    {
        var q = _db.Games.Where(g => g.IsActive).Include(g => g.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(g => g.Title.ToLower().Contains(query.Search.ToLower()));

        if (query.CategoryId.HasValue)
            q = q.Where(g => g.CategoryId == query.CategoryId);

        if (query.MinPrice.HasValue)
            q = q.Where(g => g.Price >= query.MinPrice);

        if (query.MaxPrice.HasValue)
            q = q.Where(g => g.Price <= query.MaxPrice);

        var totalCount = await q.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(g => new GameDto
            {
                Id = g.Id,
                Title = g.Title,
                Price = g.Price,
                Category = g.Category.Name
            })
            .ToListAsync();

        return new PaginatedResult<GameDto>
        {
            Items = items,
            TotalCount = totalCount,
            TotalPages = totalPages,
            CurrentPage = query.Page,
            PageSize = query.PageSize
        };
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/GetGamesDetailsHandler.cs', `using GameStore.Core.Features.Games.Queries;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetGameDetailsHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetGameDetailsHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<GameDetailDto?> Handle(GetGameDetailsQuery query)
    {
        return await _db.Games
            .Where(g => g.Id == query.Id && g.IsActive)
            .Include(g => g.Category)
            .Select(g => new GameDetailDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                Price = g.Price,
                ReleaseDate = g.ReleaseDate,
                Category = g.Category.Name
            })
            .FirstOrDefaultAsync();
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/BuyGameHandler.cs', `using GameStore.Core.Features.Orders.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class BuyGameHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public BuyGameHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<OrderDto> Handle(BuyGameCommand command)
    {
        var games = await _db.Games
            .Where(g => command.GameIds.Contains(g.Id) && g.IsActive)
            .ToListAsync();

        if (games.Count != command.GameIds.Count)
            throw new InvalidOperationException("One or more games not found.");

        var alreadyOwned = await _db.LibraryItems
            .AnyAsync(li => li.UserId == command.UserId && command.GameIds.Contains(li.GameId));

        if (alreadyOwned)
            throw new InvalidOperationException("You already own one or more of these games.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow,
            TotalPrice = games.Sum(g => g.Price),
            Status = "Completed",
            OrderItems = games.Select(g => new OrderItem
            {
                Id = Guid.NewGuid(),
                GameId = g.Id,
                Price = g.Price
            }).ToList()
        };

        _db.Orders.Add(order);

        var libraryItems = games.Select(g => new LibraryItem
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            GameId = g.Id,
            AcquiredAt = DateTime.UtcNow
        });

        _db.LibraryItems.AddRange(libraryItems);
        await _db.SaveChangesAsync();

        return new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            OrderedAt = order.CreatedAt,
            TotalAmount = order.TotalPrice,
            Status = order.Status,
            Items = order.OrderItems.Select(i => new OrderItemDto
            {
                GameId = i.GameId,
                GameTitle = games.First(g => g.Id == i.GameId).Title,
                PriceAtPurchase = i.Price
            }).ToList()
        };
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/CreateOrderHandler.cs', `using GameStore.Core.Features.Orders.Commands;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class CreateOrderHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public CreateOrderHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<Guid> Handle(CreateOrderCommand command)
    {
        var user = await _db.Users.FindAsync(command.UserId);
        if (user == null)
            throw new Exception("User not found");

        var games = await _db.Games
            .Where(g => command.GameIds.Contains(g.Id) && g.IsActive)
            .ToListAsync();

        if (games.Count != command.GameIds.Count)
            throw new Exception("Some games not found");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow,
            TotalPrice = games.Sum(g => g.Price),
            OrderItems = games.Select(g => new OrderItem
            {
                Id = Guid.NewGuid(),
                GameId = g.Id,
                Price = g.Price
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order.Id;
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/GetOrderHistoryHandler.cs', `using GameStore.Core.Features.Orders.Queries;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetOrderHistoryHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetOrderHistoryHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<List<OrderDto>> Handle(GetOrderHistoryQuery query)
    {
        return await _db.Orders
            .Where(o => o.UserId == query.UserId)
            .Include(o => o.OrderItems).ThenInclude(i => i.Game)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderedAt = o.CreatedAt,
                TotalAmount = o.TotalPrice,
                Status = o.Status,
                Items = o.OrderItems.Select(i => new OrderItemDto
                {
                    GameId = i.GameId,
                    GameTitle = i.Game.Title,
                    PriceAtPurchase = i.Price
                }).ToList()
            })
            .ToListAsync();
    }

    #endregion
}
`);

w('GameStore.Service/Implementations/GetUserLibraryHandler.cs', `using GameStore.Core.Features.Library.Queries;
using GameStore.Data.Commons;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Service.Implementations;

public class GetUserLibraryHandler
{
    #region Fields

    private readonly AppDbContext _db;

    #endregion

    #region Constructor

    public GetUserLibraryHandler(AppDbContext db) => _db = db;

    #endregion

    #region Public Methods

    public async Task<List<LibraryGameDto>> Handle(GetUserLibraryQuery query)
    {
        return await _db.LibraryItems
            .Where(li => li.UserId == query.UserId)
            .Include(li => li.Game)
            .Select(li => new LibraryGameDto
            {
                GameId = li.GameId,
                Title = li.Game.Title,
                Price = li.Game.Price,
                AcquiredAt = li.AcquiredAt
            })
            .ToListAsync();
    }

    #endregion
}
`);

console.log('service handlers fixed');
