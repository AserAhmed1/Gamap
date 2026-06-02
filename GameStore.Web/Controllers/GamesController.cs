using GameStore.Web.Models;
using GameStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Web.Controllers;

public class GamesController : AppControllerBase
{
    #region Fields

    private readonly Uri _apiBaseUri;
    private readonly IGameStoreApiClient _apiClient;

    #endregion

    #region Constructor

    public GamesController(IGameStoreApiClient apiClient, IConfiguration configuration)
    {
        _apiClient = apiClient;
        _apiBaseUri = new Uri(configuration["Api:BaseUrl"] ?? "http://localhost:5275/");
    }

    #endregion

    #region Actions

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await CreateDashboardModelAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Browse()
    {
        var model = await CreateDashboardModelAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var response = await _apiClient.GetGameDetailsAsync(id);

        if (response is null || string.Equals(response.Status, "error", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = response?.Message ?? "Game not found.";
            return RedirectToAction(nameof(Index));
        }

        if (response.Data is not null)
            response.Data.CoverImageUrl = ResolveImageUrl(response.Data.CoverImageUrl);

        ViewBag.IsWishlisted = (await GetWishlistGameIdsAsync()).Contains(id);
        return View(response.Data);
    }

    [HttpPost]
    public async Task<IActionResult> AddToWishlist(Guid gameId, string? returnUrl = null)
    {
        if (CurrentUserId is null)
        {
            TempData["Error"] = "Please login first.";
            return RedirectToAction("Login", "Auth");
        }

        var result = await _apiClient.AddToWishlistAsync(new WishlistItemRequest
        {
            UserId = CurrentUserId.Value,
            GameId = gameId
        });

        TempData[string.Equals(result?.Status, "success", StringComparison.OrdinalIgnoreCase) ? "Success" : "Error"] =
            result?.Message ?? "Failed to update wishlist.";
        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromWishlist(Guid gameId, string? returnUrl = null)
    {
        if (CurrentUserId is null)
        {
            TempData["Error"] = "Please login first.";
            return RedirectToAction("Login", "Auth");
        }

        var result = await _apiClient.RemoveFromWishlistAsync(new WishlistItemRequest
        {
            UserId = CurrentUserId.Value,
            GameId = gameId
        });

        TempData[string.Equals(result?.Status, "success", StringComparison.OrdinalIgnoreCase) ? "Success" : "Error"] =
            result?.Message ?? "Failed to update wishlist.";
        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> Buy(Guid gameId)
    {
        if (CurrentUserId is null)
        {
            TempData["Error"] = "Please login first.";
            return RedirectToAction("Login", "Auth");
        }

        var result = await _apiClient.BuyGamesAsync(new BuyGameRequest
        {
            UserId = CurrentUserId.Value,
            GameIds = [gameId]
        });

        TempData[string.Equals(result?.Status, "success", StringComparison.OrdinalIgnoreCase) ? "Success" : "Error"] =
            result?.Message ?? "Failed to create order.";

        return RedirectToAction(nameof(Index));
    }

    #endregion

    #region Helpers

    private async Task<DashboardViewModel> CreateDashboardModelAsync()
    {
        var response = await _apiClient.GetGamesAsync();
        var wishlistIds = await GetWishlistGameIdsAsync();
        var model = new DashboardViewModel
        {
            CurrentUserId = CurrentUserId,
            CurrentDisplayName = CurrentDisplayName,
            Games = (response?.Data?.Items ?? [])
                .Select(game =>
                {
                    game.CoverImageUrl = ResolveImageUrl(game.CoverImageUrl);
                    return game;
                })
                .ToList(),
            WishlistGameIds = wishlistIds,
            Message = TempData["Success"]?.ToString()
        };

        ViewBag.Error = string.Equals(response?.Status, "error", StringComparison.OrdinalIgnoreCase)
            ? response?.Message
            : null;
        return model;
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    private string ResolveImageUrl(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return string.Empty;

        if (imageUrl.StartsWith('/'))
            return new Uri(_apiBaseUri, imageUrl).ToString();

        return imageUrl;
    }

    private async Task<HashSet<Guid>> GetWishlistGameIdsAsync()
    {
        if (CurrentUserId is null)
            return [];

        var wishlistResponse = await _apiClient.GetWishlistAsync(CurrentUserId.Value);
        return wishlistResponse?.Data?
            .Select(game => game.Id)
            .ToHashSet() ?? [];
    }

    #endregion
}
