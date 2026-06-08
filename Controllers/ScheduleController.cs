using Microsoft.AspNetCore.Mvc;

namespace webcamp.Controllers
{
    public class ScheduleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
