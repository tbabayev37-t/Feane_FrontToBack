using Microsoft.AspNetCore.Mvc;

namespace FeaneFrontToBack.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
