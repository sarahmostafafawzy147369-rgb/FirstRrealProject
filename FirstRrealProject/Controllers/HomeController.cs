using Microsoft.AspNetCore.Mvc;

namespace FirstRrealProject.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
