using Microsoft.AspNetCore.Mvc;

namespace LaundryService.Controllers
{
    public class EmployeeScreenController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/Employee/EmployeeScreen.cshtml");
        }
    }
}
