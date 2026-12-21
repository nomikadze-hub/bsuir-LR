using Microsoft.AspNetCore.Mvc;

namespace Liubarski.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
