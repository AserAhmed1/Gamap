using System.Net.Http.Json;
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
