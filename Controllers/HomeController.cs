using KazStroyWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KazStroyWeb.Controllers
{
    public class HomeController
        : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction(
                "Index",
                "Menu");
        }
    }
}
