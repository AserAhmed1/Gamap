using GameStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Web.Controllers;

public class WishlistController : AppControllerBase
{
#region Fields
    private readonly IGameStoreApiClient _apiClient;

#endregion
#region Constructor

    public WishlistController(IGameStoreApiClient apiClient)
    {
        _apiClient = apiClient;
    }

#endregion
#region Actions

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (CurrentUserId is null)
        {
            TempData["Error"] = "Please login first.";
            return RedirectToAction("Login", "Auth");
        }

        var response = await _apiClient.GetWishlistAsync(CurrentUserId.Value);
        ViewBag.Error = string.Equals(response?.Status, "error", StringComparison.OrdinalIgnoreCase)
            ? response?.Message
            : null;

        return View(response?.Data ?? []);
    }






#endregion
}
