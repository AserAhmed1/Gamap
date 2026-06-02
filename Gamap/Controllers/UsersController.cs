using GameStore.Api.Base;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

public class UsersController : BaseController
{
    #region Actions

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok" });

    #endregion
}
