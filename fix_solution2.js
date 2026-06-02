const fs = require('fs');
const path = require('path');
const root = __dirname;
let touched = 0;
function write(rel, content) {
  fs.mkdirSync(path.dirname(path.join(root, rel)), { recursive: true });
  fs.writeFileSync(path.join(root, rel), content, 'utf8');
  touched++;
}

const handlerDefs = {
  'GameStore.Core/Features/Games/Handlers/UpdateGameHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class UpdateGameHandler : IRequestHandler<UpdateGameCommand, ApiResponse<bool>>
{
    #region Fields
    private readonly IGameService _gameService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public UpdateGameHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<bool>> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var existingGame = await _gameService.GetGameDetailsAsync(request.Id, cancellationToken);
        if (existingGame is null)
            return ApiResponse<bool>.Fail("Game not found");
        _mapper.Map(request, existingGame);
        var result = await _gameService.UpdateGameAsync(existingGame, cancellationToken);
        return ApiResponse<bool>.Success(result, "Game updated successfully");
    }
    #endregion
}`,
  'GameStore.Core/Features/Games/Handlers/DeleteGameHandler.cs': `using GameStore.Core.Features.Games.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class DeleteGameHandler : IRequestHandler<DeleteGameCommand, ApiResponse<bool>>
{
    #region Fields
    private readonly IGameService _gameService;
    #endregion
    #region Constructor
    public DeleteGameHandler(IGameService gameService) => _gameService = gameService;
    #endregion
    #region Handle
    public async Task<ApiResponse<bool>> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        var result = await _gameService.DeleteGameAsync(request.Id, cancellationToken);
        return result ? ApiResponse<bool>.Success(true, "Game deleted successfully") : ApiResponse<bool>.Fail("Game not found");
    }
    #endregion
}`,
  'GameStore.Core/Features/Games/Handlers/GetGamesDetailsHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Games.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Games.Handlers;

public class GetGamesDetailsHandler : IRequestHandler<GetGameDetailsQuery, ApiResponse<GameDetailDto>>
{
    #region Fields
    private readonly IGameService _gameService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public GetGamesDetailsHandler(IGameService gameService, IMapper mapper)
    {
        _gameService = gameService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<GameDetailDto>> Handle(GetGameDetailsQuery request, CancellationToken cancellationToken)
    {
        var game = await _gameService.GetGameDetailsAsync(request.Id, cancellationToken);
        if (game is null) return ApiResponse<GameDetailDto>.Fail("Game not found");
        return ApiResponse<GameDetailDto>.Success(_mapper.Map<GameDetailDto>(game));
    }
    #endregion
}`,
  'GameStore.Core/Features/Users/Handlers/LoginUserHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class LoginUserHandler : IRequestHandler<LoginUserCommand, ApiResponse<UserDto>>
{
    #region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public LoginUserHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<UserDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.LoginAsync(request.Email, request.Username, request.Password, cancellationToken);
        var dto = _mapper.Map<UserDto>(result.User);
        dto.Token = result.Token;
        return ApiResponse<UserDto>.Success(dto, "Login successful");
    }
    #endregion
}`,
  'GameStore.Core/Features/Users/Handlers/RegisterUserHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Entities;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, ApiResponse<Guid>>
{
    #region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public RegisterUserHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(request);
        var id = await _userService.RegisterAsync(user, request.Password, cancellationToken);
        return ApiResponse<Guid>.Success(id, "User registered successfully");
    }
    #endregion
}`,
  'GameStore.Core/Features/Users/Handlers/GetUserProfileHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Users.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class GetUserProfileHandler : IRequestHandler<GetUserProfileQuery, ApiResponse<UserDto>>
{
    #region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public GetUserProfileHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<UserDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserByIdAsync(request.UserId, cancellationToken);
        if (user is null) return ApiResponse<UserDto>.Fail("User not found");
        return ApiResponse<UserDto>.Success(_mapper.Map<UserDto>(user));
    }
    #endregion
}`,
  'GameStore.Core/Features/Users/Handlers/UpdateUserProfileHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, ApiResponse<UserDto>>
{
    #region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public UpdateUserProfileHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<UserDto>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserByIdAsync(request.UserId, cancellationToken);
        if (user is null) return ApiResponse<UserDto>.Fail("User not found");
        _mapper.Map(request.Request, user);
        await _userService.UpdateUserAsync(user, cancellationToken);
        return ApiResponse<UserDto>.Success(_mapper.Map<UserDto>(user), "Profile updated successfully");
    }
    #endregion
}`,
  'GameStore.Core/Features/Users/Handlers/ResetPasswordHandler.cs': `using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, ApiResponse<string>>
{
    #region Fields
    private readonly IUserService _userService;
    #endregion
    #region Constructor
    public ResetPasswordHandler(IUserService userService) => _userService = userService;
    #endregion
    #region Handle
    public async Task<ApiResponse<string>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        await _userService.ResetPasswordAsync(request.Email, request.Username, request.NewPassword, cancellationToken);
        return ApiResponse<string>.Success("Password reset successfully.", "Password reset successfully.");
    }
    #endregion
}`,
  'GameStore.Core/Features/Orders/Handlers/BuyGameHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Orders.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Orders.Handlers;

public class BuyGameHandler : IRequestHandler<BuyGameCommand, ApiResponse<OrderDto>>
{
    #region Fields
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public BuyGameHandler(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<OrderDto>> Handle(BuyGameCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderService.BuyGamesAsync(request.UserId, request.GameIds, cancellationToken);
        return ApiResponse<OrderDto>.Success(_mapper.Map<OrderDto>(order), "Purchase successful");
    }
    #endregion
}`,
  'GameStore.Core/Features/Orders/Handlers/CreateOrderHandler.cs': `using GameStore.Core.Features.Orders.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Orders.Handlers;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, ApiResponse<Guid>>
{
    #region Fields
    private readonly IOrderService _orderService;
    #endregion
    #region Constructor
    public CreateOrderHandler(IOrderService orderService) => _orderService = orderService;
    #endregion
    #region Handle
    public async Task<ApiResponse<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var id = await _orderService.CreateOrderAsync(request.UserId, request.GameIds, cancellationToken);
        return ApiResponse<Guid>.Success(id, "Order created successfully");
    }
    #endregion
}`,
  'GameStore.Core/Features/Orders/Handlers/GetOrderHistoryHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Orders.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Orders.Handlers;

public class GetOrderHistoryHandler : IRequestHandler<GetOrderHistoryQuery, ApiResponse<IReadOnlyList<OrderDto>>>
{
    #region Fields
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public GetOrderHistoryHandler(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<IReadOnlyList<OrderDto>>> Handle(GetOrderHistoryQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetOrderHistoryAsync(request.UserId, cancellationToken);
        return ApiResponse<IReadOnlyList<OrderDto>>.Success(_mapper.Map<IReadOnlyList<OrderDto>>(orders));
    }
    #endregion
}`,
  'GameStore.Core/Features/Wishlist/Handlers/AddWishlistItemHandler.cs': `using GameStore.Core.Features.Wishlist.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Handlers;

public class AddWishlistItemHandler : IRequestHandler<AddWishlistItemCommand, ApiResponse<bool>>
{
    #region Fields
    private readonly IWishlistService _wishlistService;
    #endregion
    #region Constructor
    public AddWishlistItemHandler(IWishlistService wishlistService) => _wishlistService = wishlistService;
    #endregion
    #region Handle
    public async Task<ApiResponse<bool>> Handle(AddWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var result = await _wishlistService.AddToWishlistAsync(request.UserId, request.GameId, cancellationToken);
        return result ? ApiResponse<bool>.Success(true, "Added to wishlist") : ApiResponse<bool>.Fail("Could not add to wishlist");
    }
    #endregion
}`,
  'GameStore.Core/Features/Wishlist/Handlers/RemoveWishlistItemHandler.cs': `using GameStore.Core.Features.Wishlist.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Handlers;

public class RemoveWishlistItemHandler : IRequestHandler<RemoveWishlistItemCommand, ApiResponse<bool>>
{
    #region Fields
    private readonly IWishlistService _wishlistService;
    #endregion
    #region Constructor
    public RemoveWishlistItemHandler(IWishlistService wishlistService) => _wishlistService = wishlistService;
    #endregion
    #region Handle
    public async Task<ApiResponse<bool>> Handle(RemoveWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var result = await _wishlistService.RemoveFromWishlistAsync(request.UserId, request.GameId, cancellationToken);
        return result ? ApiResponse<bool>.Success(true, "Removed from wishlist") : ApiResponse<bool>.Fail("Could not remove from wishlist");
    }
    #endregion
}`,
  'GameStore.Core/Features/Wishlist/Handlers/GetUserWishlistHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Wishlist.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Handlers;

public class GetUserWishlistHandler : IRequestHandler<GetUserWishlistQuery, ApiResponse<IReadOnlyList<GameDto>>>
{
    #region Fields
    private readonly IWishlistService _wishlistService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public GetUserWishlistHandler(IWishlistService wishlistService, IMapper mapper)
    {
        _wishlistService = wishlistService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<IReadOnlyList<GameDto>>> Handle(GetUserWishlistQuery request, CancellationToken cancellationToken)
    {
        var items = await _wishlistService.GetUserWishlistAsync(request.UserId, cancellationToken);
        var games = items.Select(i => i.Game).ToList();
        return ApiResponse<IReadOnlyList<GameDto>>.Success(_mapper.Map<IReadOnlyList<GameDto>>(games));
    }
    #endregion
}`,
  'GameStore.Core/Features/Library/Handlers/GetUserLibraryHandler.cs': `using AutoMapper;
using GameStore.Core.Features.Library.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Library.Handlers;

public class GetUserLibraryHandler : IRequestHandler<GetUserLibraryQuery, ApiResponse<IReadOnlyList<LibraryItemDto>>>
{
    #region Fields
    private readonly ILibraryService _libraryService;
    private readonly IMapper _mapper;
    #endregion
    #region Constructor
    public GetUserLibraryHandler(ILibraryService libraryService, IMapper mapper)
    {
        _libraryService = libraryService;
        _mapper = mapper;
    }
    #endregion
    #region Handle
    public async Task<ApiResponse<IReadOnlyList<LibraryItemDto>>> Handle(GetUserLibraryQuery request, CancellationToken cancellationToken)
    {
        var items = await _libraryService.GetUserLibraryAsync(request.UserId, cancellationToken);
        return ApiResponse<IReadOnlyList<LibraryItemDto>>.Success(_mapper.Map<IReadOnlyList<LibraryItemDto>>(items));
    }
    #endregion
}`,
};

Object.entries(handlerDefs).forEach(([rel, content]) => write(rel, content));

write('GameStore.Core/Wrappers/ApiResponse.cs', `namespace GameStore.Core.Wrappers;

public class ApiResponse<T>
{
    #region Properties

    public string Status { get; set; } = null!;
    public string Message { get; set; } = null!;
    public T? Data { get; set; }
    public object? Errors { get; set; }

    #endregion

    #region Factory Methods

    public static ApiResponse<T> Success(T data, string message = "OK")
        => new() { Status = "success", Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, object? errors = null)
        => new() { Status = "error", Message = message, Errors = errors };

    #endregion
}
`);

['ValidationException', 'ConflictException', 'NotFoundException'].forEach(name => {
  write(`GameStore.Core/Exceptions/${name}.cs`, `namespace GameStore.Core.Exceptions;

public class ${name} : Exception
{
    #region Constructor

    public ${name}(string message) : base(message)
    {
    }

    #endregion
}
`);
});

write('GameStore.Web/Services/GameStoreApiClient.cs', `using System.Net.Http.Json;
using GameStore.Web.Models;

namespace GameStore.Web.Services;

public class GameStoreApiClient : IGameStoreApiClient
{
    #region Fields

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    #endregion

    #region Constructor

    public GameStoreApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    #endregion

    #region Public Methods

    public async Task<ApiResponse<Guid>?> RegisterAsync(RegisterUserRequest request)
        => await PostAsync<RegisterUserRequest, Guid>("api/users/register", request);

    public async Task<ApiResponse<UserProfileDto>?> LoginAsync(LoginUserRequest request)
        => await PostAsync<LoginUserRequest, UserProfileDto>("api/users/login", request);

    public async Task<ApiResponse<string>?> ResetPasswordAsync(ResetPasswordRequest request)
        => await PostAsync<ResetPasswordRequest, string>("api/users/reset-password", request);

    public async Task<ApiResponse<UserProfileDto>?> GetProfileAsync(Guid userId)
        => await GetAsync<UserProfileDto>($"api/users/profile/{userId}");

    public async Task<ApiResponse<UserProfileDto>?> UpdateProfileAsync(Guid userId, UpdateUserRequest request)
        => await PutAsync<UpdateUserRequest, UserProfileDto>($"api/users/profile/{userId}", request);

    public async Task<ApiResponse<PaginatedResult<GameDto>>?> GetGamesAsync()
        => await GetAsync<PaginatedResult<GameDto>>("api/games?page=1&pageSize=100");

    public async Task<ApiResponse<GameDetailDto>?> GetGameDetailsAsync(Guid id)
        => await GetAsync<GameDetailDto>($"api/games/{id}");

    public async Task<ApiResponse<List<LibraryGameDto>>?> GetLibraryAsync()
        => await GetAsync<List<LibraryGameDto>>("api/library");

    public async Task<ApiResponse<List<GameDto>>?> GetWishlistAsync(Guid userId)
        => await GetAsync<List<GameDto>>($"api/wishlist?userId={userId}");

    public async Task<ApiResponse<object>?> AddToWishlistAsync(WishlistItemRequest request)
        => await PostAsync<WishlistItemRequest, object>("api/wishlist", request);

    public async Task<ApiResponse<object>?> RemoveFromWishlistAsync(WishlistItemRequest request)
        => await DeleteAsync<object>($"api/wishlist?userId={request.UserId}&gameId={request.GameId}");

    public async Task<ApiResponse<List<OrderDto>>?> GetOrderHistoryAsync(Guid userId)
        => await GetAsync<List<OrderDto>>($"api/order/history?userId={userId}");

    public async Task<ApiResponse<OrderDto>?> BuyGamesAsync(BuyGameRequest request)
        => await PostAsync<BuyGameRequest, OrderDto>("api/order/buy", request);

    #endregion

    #region Private Methods

    private async Task<ApiResponse<T>?> GetAsync<T>(string url)
    {
        AddBearerToken();
        using var response = await _httpClient.GetAsync(url);
        return await ReadResponseAsync<T>(response);
    }

    private async Task<ApiResponse<TResponse>?> PostAsync<TRequest, TResponse>(string url, TRequest body)
    {
        AddBearerToken();
        using var response = await _httpClient.PostAsJsonAsync(url, body);
        return await ReadResponseAsync<TResponse>(response);
    }

    private async Task<ApiResponse<TResponse>?> PutAsync<TRequest, TResponse>(string url, TRequest body)
    {
        AddBearerToken();
        using var response = await _httpClient.PutAsJsonAsync(url, body);
        return await ReadResponseAsync<TResponse>(response);
    }

    private async Task<ApiResponse<TResponse>?> DeleteAsync<TResponse>(string url)
    {
        AddBearerToken();
        using var response = await _httpClient.DeleteAsync(url);
        return await ReadResponseAsync<TResponse>(response);
    }

    private void AddBearerToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
        _httpClient.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? null
            : new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    private static async Task<ApiResponse<T>?> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        ApiResponse<T>? payload = null;
        if (response.Content.Headers.ContentLength is not 0)
        {
            try { payload = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(); }
            catch { /* fallback below */ }
        }
        if (payload is not null) return payload;
        return new ApiResponse<T>
        {
            Status = response.IsSuccessStatusCode ? "success" : "error",
            Message = response.IsSuccessStatusCode ? "Request completed." : $"Request failed ({(int)response.StatusCode} {response.ReasonPhrase})."
        };
    }

    #endregion
}
`);

write('Gamap/Middleware/ExceptionMiddleware.cs', `using FluentValidation;
using GameStore.Core.Wrappers;

namespace GameStore.Api.Middleware;

public class ExceptionMiddleware
{
    #region Fields

    private readonly RequestDelegate _next;

    #endregion

    #region Constructor

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    #endregion

    #region Public Methods

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail("Validation failed", errors));
        }
        catch (Exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail("Something went wrong"));
        }
    }

    #endregion
}
`);

console.log(`fix_solution2 wrote ${touched} files`);
