using Microsoft.AspNetCore.Mvc;

namespace FeaneFrontToBack.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
