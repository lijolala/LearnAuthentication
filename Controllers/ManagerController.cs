using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MultiPersonaApp.Controllers
{
    [Authorize(Policy = "ViewReports")]
    public class ManagerController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Reports() => View();
    }
}
