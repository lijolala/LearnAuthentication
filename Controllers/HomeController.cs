using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiPersonaApp.Models;
using MultiPersonaApp.Services;
using System.Security.Claims;

namespace MultiPersonaApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AuthorizationConfigService _authService;

    public HomeController(AuthorizationConfigService authService)
    {
        _authService = authService;
    }

    [Authorize(Policy = "ViewDashboard")]
    public IActionResult Index()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        ViewBag.Role = role;
        ViewBag.Permissions = _authService.GetPermissions(role);
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
