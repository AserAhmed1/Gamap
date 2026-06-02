using GameStore.Web.Models;
using GameStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Web.Controllers;

public class AuthController : AppControllerBase
{
#region Fields

    private readonly IGameStoreApiClient _apiClient;

#endregion
#region Constructor


    public AuthController(IGameStoreApiClient apiClient)
    {
        _apiClient = apiClient;
    }

#endregion
#region Actions

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiClient.LoginAsync(new LoginUserRequest
        {
            Email = model.Email,
            Username = model.Username,
            Password = model.Password
        });

        if (result?.Data is null || !string.Equals(result.Status, "success", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, result?.Message ?? "Login failed.");
            return View(model);
        }

        SetCurrentUser(result.Data.Id, result.Data.DisplayName, result.Data.AvatarUrl, result.Data.Token);
        TempData["Success"] = $"Welcome back, {result.Data.DisplayName}.";
        return RedirectToAction("Index", "Games");
    }
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiClient.RegisterAsync(new RegisterUserRequest
        {
            Username = model.Username,
            Email = model.Email,
            Password = model.Password,
            DisplayName = model.DisplayName
        });

        if (result?.Data is null || !string.Equals(result.Status, "success", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, result?.Message ?? "Registration failed.");
            return View(model);
        }

        TempData["Success"] = "Account created. Please login.";
        return RedirectToAction(nameof(Login));
    }
    [HttpGet]
    public IActionResult ResetPassword()
    {
        return View(new ResetPasswordViewModel());
    }
    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiClient.ResetPasswordAsync(new ResetPasswordRequest
        {
            Email = model.Email,
            Username = model.Username,
            NewPassword = model.NewPassword
        });

        if (!string.Equals(result?.Status, "success", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, result?.Message ?? "Password reset failed.");
            return View(model);
        }

        TempData["Success"] = "Password reset. Please login.";
        return RedirectToAction(nameof(Login));
    }
    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Success"] = "Logged out.";
        return RedirectToAction(nameof(Login));
    }





#endregion
}
