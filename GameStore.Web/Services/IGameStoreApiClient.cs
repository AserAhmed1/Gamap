using GameStore.Web.Models;

namespace GameStore.Web.Services;

public interface IGameStoreApiClient
{
    #region Members

    Task<ApiResponse<Guid>?> RegisterAsync(RegisterUserRequest request);
    Task<ApiResponse<UserProfileDto>?> LoginAsync(LoginUserRequest request);
    Task<ApiResponse<string>?> ResetPasswordAsync(ResetPasswordRequest request);
    Task<ApiResponse<UserProfileDto>?> GetProfileAsync(Guid userId);
    Task<ApiResponse<UserProfileDto>?> UpdateProfileAsync(Guid userId, UpdateUserRequest request);
    Task<ApiResponse<PaginatedResult<GameDto>>?> GetGamesAsync();
    Task<ApiResponse<GameDetailDto>?> GetGameDetailsAsync(Guid id);
    Task<ApiResponse<List<LibraryGameDto>>?> GetLibraryAsync();
    Task<ApiResponse<List<GameDto>>?> GetWishlistAsync(Guid userId);
    Task<ApiResponse<object>?> AddToWishlistAsync(WishlistItemRequest request);
    Task<ApiResponse<object>?> RemoveFromWishlistAsync(WishlistItemRequest request);
    Task<ApiResponse<List<OrderDto>>?> GetOrderHistoryAsync(Guid userId);
    Task<ApiResponse<OrderDto>?> BuyGamesAsync(BuyGameRequest request);

    #endregion
}
