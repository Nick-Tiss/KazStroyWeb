using Microsoft.AspNetCore.Mvc;
using KazStroyWeb.Models;
using System.Linq;

namespace KazStroyWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Test()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Login");
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user =
                _context.Users
                .FirstOrDefault(u =>
                    u.Login == model.Login &&
                    u.PasswordHash == model.Password);

            if (user == null)
            {
                ViewBag.Error =
                    "Неверный логин или пароль";

                return View(model);
            }



            HttpContext.Session.SetInt32(
                "UserId",
                user.UserId);



            HttpContext.Session.SetString(
                "UserName",
                user.FullName);



            HttpContext.Session.SetString(
                "Role",
                user.Role);

            if (user.WarehouseId != null)
            {
                HttpContext.Session.SetInt32(
                    "WarehouseId",
                    user.WarehouseId.Value);
            }



            return RedirectToAction(
                "Index",
                "Menu");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Login");
        }
    }
}