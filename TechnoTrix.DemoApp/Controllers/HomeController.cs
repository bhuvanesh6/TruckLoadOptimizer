using Microsoft.AspNetCore.Mvc;

namespace TechnoTrix.DemoApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}