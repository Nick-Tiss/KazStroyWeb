using Microsoft.AspNetCore.Mvc;

namespace KazStroyWeb.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}