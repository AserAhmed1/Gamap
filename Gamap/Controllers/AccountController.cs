using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Features.Users.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

public class AccountController : Controller
{
    #region Fields

    private const string UserIdSessionKey = "UserId";
    private readonly IMediator _mediator;

    #endregion

    #region Constructor

    public AccountController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region Actions

    [HttpGet]
    public IActionResult Register() => View(new RegisterUserRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        ValidateRequired(request.Email, nameof(request.Email));
        ValidateRequired(request.Username, nameof(request.Username));
        ValidateRequired(request.DisplayName, nameof(request.DisplayName));
        ValidateRequired(request.Password, nameof(request.Password));

        if (!ModelState.IsValid)
            return View(request);

        var command = new RegisterUserCommand
        {
            Username = request.Username,
            Email = request.Email,
            DisplayName = request.DisplayName,
            Password = request.Password
        };

        var response = await _mediator.Send(command);
        if (response.Status == "success")
        {
            HttpContext.Session.SetString(UserIdSessionKey, response.Data.ToString()!);
            TempData["Toast"] = "Registered successfully";
            return RedirectToAction(nameof(Profile));
        }

        ModelState.AddModelError(string.Empty, response.Message);
        return View(request);
    }

    [HttpGet]
    public IActionResult Login() => View(new LoginUserRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginUserRequest request)
    {
        ValidateRequired(request.Email, nameof(request.Email));
        ValidateRequired(request.Username, nameof(request.Username));
        ValidateRequired(request.Password, nameof(request.Password));

        if (!ModelState.IsValid)
            return View(request);

        var response = await _mediator.Send(new LoginUserCommand
        {
            Email = request.Email,
            Username = request.Username,
            Password = request.Password
        });

        if (response.Status == "success")
        {
            HttpContext.Session.SetString(UserIdSessionKey, response.Data!.Id.ToString());
            TempData["Toast"] = "Logged in";
            return RedirectToAction(nameof(Profile));
        }

        ModelState.AddModelError(string.Empty, response.Message);
        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove(UserIdSessionKey);
        TempData["Toast"] = "Logged out";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = GetUserIdFromSession();
        if (userId == null)
            return RedirectToAction(nameof(Login));

        var response = await _mediator.Send(new GetUserProfileQuery(userId.Value));
        if (response.Status == "success")
        {
            var profile = response.Data!;
            var model = new UpdateUserRequest
            {
                Email = profile.Email,
                Username = profile.Username,
                DisplayName = profile.DisplayName
            };

            ViewBag.Profile = profile;
            return View(model);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(UpdateUserRequest request)
    {
        var userId = GetUserIdFromSession();
        if (userId == null)
            return RedirectToAction(nameof(Login));

        ValidateRequired(request.Email, nameof(request.Email));
        ValidateRequired(request.Username, nameof(request.Username));
        ValidateRequired(request.DisplayName, nameof(request.DisplayName));

        if (!ModelState.IsValid)
        {
            var profileResponse = await _mediator.Send(new GetUserProfileQuery(userId.Value));
            ViewBag.Profile = profileResponse.Data;
            return View(request);
        }

        var response = await _mediator.Send(new UpdateUserProfileCommand
        {
            UserId = userId.Value,
            Request = request
        });

        if (response.Status == "success")
        {
            TempData["Toast"] = "Profile updated";
            ViewBag.Profile = response.Data;
        }
        else
        {
            ModelState.AddModelError(string.Empty, response.Message);
            var profileResponse = await _mediator.Send(new GetUserProfileQuery(userId.Value));
            ViewBag.Profile = profileResponse.Data;
        }

        return View(request);
    }

    #endregion

    #region Helpers

    private Guid? GetUserIdFromSession()
    {
        var raw = HttpContext.Session.GetString(UserIdSessionKey);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private void ValidateRequired(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            ModelState.AddModelError(fieldName, $"{fieldName} is required");
    }

    #endregion
}
