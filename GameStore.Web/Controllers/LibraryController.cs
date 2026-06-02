using GameStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Web.Controllers;

public class LibraryController : AppControllerBase
{
#region Fields

    private readonly IGameStoreApiClient _apiClient;

#endregion
#region Constructor


    public LibraryController(IGameStoreApiClient apiClient)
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
            return RedirectToAction("Login", "Auth");
        }

        var response = await _apiClient.GetLibraryAsync();
        ViewBag.Error = string.Equals(response?.Status, "error", StringComparison.OrdinalIgnoreCase)
            ? response?.Message
            : null;

        return View(response?.Data ?? []);
    }





#endregion
}
