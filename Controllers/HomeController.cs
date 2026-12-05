using Microsoft.AspNetCore.Mvc;

namespace AutoServiceXYZ.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => View();
}
