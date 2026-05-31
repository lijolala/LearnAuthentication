using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MultiPersonaApp.Controllers
{
    [Authorize(Policy = "ViewContent")]
    public class ContentController : Controller
    {
        public IActionResult Index() => View();
    }
}
