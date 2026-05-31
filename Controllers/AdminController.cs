using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiPersonaApp.Services;

namespace MultiPersonaApp.Controllers
{
    [Authorize(Policy = "ManageUsers")]
    public class AdminController : Controller
    {
        private readonly AuthorizationConfigService _authService;

        public AdminController(AuthorizationConfigService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            var users = _authService.GetAllUsers();
            return View(users);
        }

        [Authorize(Policy = "ManageSettings")]
        public IActionResult Settings()
        {
            return View();
        }
    }
}
