using Microsoft.AspNetCore.Mvc;

namespace LaundryService.Controllers
{
    public class AccessDeniedController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/AccessDenied.cshtml");
        }
    }
}
