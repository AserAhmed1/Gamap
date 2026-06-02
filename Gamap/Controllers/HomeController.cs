using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

public class HomeController : Controller
{
    #region Actions

    public IActionResult Index() => View();

    #endregion
}
