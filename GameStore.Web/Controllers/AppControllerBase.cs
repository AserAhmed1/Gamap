using Microsoft.AspNetCore.Mvc;
namespace GameStore.Web.Controllers;
public abstract class AppControllerBase : Controller
{
#region Session Properties

    protected Guid? CurrentUserId
    {
        get
        {
            var rawId = HttpContext.Session.GetString("CurrentUserId");
            return Guid.TryParse(rawId, out var parsed) ? parsed : null;
        }
    }
    protected string? CurrentDisplayName => HttpContext.Session.GetString("CurrentDisplayName");
    protected string? CurrentAvatarUrl => HttpContext.Session.GetString("CurrentAvatarUrl");

#endregion
#region Protected Methods

    protected void SetCurrentUser(Guid userId, string displayName, string? avatarUrl = null, string? token = null)
    {
        HttpContext.Session.SetString("CurrentUserId", userId.ToString());
        HttpContext.Session.SetString("CurrentDisplayName", displayName);
        if (!string.IsNullOrWhiteSpace(avatarUrl))
            HttpContext.Session.SetString("CurrentAvatarUrl", avatarUrl);
        else
            HttpContext.Session.Remove("CurrentAvatarUrl");
        if (!string.IsNullOrWhiteSpace(token))
            HttpContext.Session.SetString("JwtToken", token);
    }






#endregion
}
