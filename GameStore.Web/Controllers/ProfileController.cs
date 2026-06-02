using GameStore.Web.Models;
using GameStore.Web.Services;
using Microsoft.AspNetCore.Mvc;
namespace GameStore.Web.Controllers;
public class ProfileController : AppControllerBase
{
#region Fields

    private readonly IGameStoreApiClient _apiClient;

#endregion
#region Constructor


    public ProfileController(IGameStoreApiClient apiClient)
    {
        _apiClient = apiClient;
    }

#endregion
#region Actions

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (CurrentUserId is null)
            return RedirectToAction("Login", "Auth");
        var profileResponse = await _apiClient.GetProfileAsync(CurrentUserId.Value);
        if (profileResponse?.Data is null)
        {
            TempData["Error"] = profileResponse?.Message ?? "Could not load profile.";
            return RedirectToAction("Index", "Games");
        }
        return View(profileResponse.Data);
    }
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        if (CurrentUserId is null)
            return RedirectToAction("Login", "Auth");
        var profileResponse = await _apiClient.GetProfileAsync(CurrentUserId.Value);
        if (profileResponse?.Data is null)
        {
            TempData["Error"] = profileResponse?.Message ?? "Could not load profile.";
            return RedirectToAction(nameof(Index));
        }
        var model = new ProfileEditViewModel
        {
            UserId = profileResponse.Data.Id,
            Username = profileResponse.Data.Username,
            Email = profileResponse.Data.Email,
            DisplayName = profileResponse.Data.DisplayName
        };
        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(ProfileEditViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var response = await _apiClient.UpdateProfileAsync(CurrentUserId!.Value, new UpdateUserRequest
        {
            Username = model.Username,
            Email = model.Email,
            DisplayName = model.DisplayName
        });
        if (!string.Equals(response?.Status, "success", StringComparison.OrdinalIgnoreCase) || response?.Data is null)
        {
            ModelState.AddModelError(string.Empty, response?.Message ?? "Profile update failed.");
            return View(model);
        }
        SetCurrentUser(response.Data.Id, response.Data.DisplayName, response.Data.AvatarUrl);
        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> UploadAvatar(IFormFile avatar)
    {
        if (CurrentUserId is null)
            return RedirectToAction("Login", "Auth");
        if (avatar is null || avatar.Length == 0)
        {
            TempData["Error"] = "Please select an image.";
            return RedirectToAction(nameof(Index));
        }
        var allowed = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (!allowed.Contains(avatar.ContentType))
        {
            TempData["Error"] = "Only JPG, PNG, GIF or WEBP images allowed.";
            return RedirectToAction(nameof(Index));
        }
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "avatars");
        Directory.CreateDirectory(uploadsFolder);
        var ext = Path.GetExtension(avatar.FileName).ToLowerInvariant();
        foreach (var existingFile in Directory.GetFiles(uploadsFolder, $"{CurrentUserId}_*.*"))
        {
            System.IO.File.Delete(existingFile);
        }

        var fileName = $"{CurrentUserId}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
        var filePath = Path.Combine(uploadsFolder, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await avatar.CopyToAsync(stream);
        }
        var avatarUrl = $"/avatars/{fileName}";
        var response = await _apiClient.UpdateProfileAsync(CurrentUserId.Value, new UpdateUserRequest
        {
            AvatarUrl = avatarUrl
        });

        if (!string.Equals(response?.Status, "success", StringComparison.OrdinalIgnoreCase) || response?.Data is null)
        {
            System.IO.File.Delete(filePath);
            TempData["Error"] = response?.Message ?? "Avatar update failed.";
            return RedirectToAction(nameof(Index));
        }

        SetCurrentUser(response.Data.Id, response.Data.DisplayName, response.Data.AvatarUrl);
        TempData["Success"] = "Avatar updated!";
        return RedirectToAction(nameof(Index));
    }





#endregion
}
