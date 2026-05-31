using KazStroyWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace KazStroyWeb.Controllers
{
    public class SupplyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SupplyController(
            ApplicationDbContext context)
        {
            _context =
                context;
        }

        public IActionResult Index()
        {
            var role =

                HttpContext.Session
                .GetString(
                    "Role");



            if (
                role != "Admin"
                &&
                role != "Owner")
            {
                return RedirectToAction(
                    "Index",
                    "Menu");
            }



            var supplies =
                _context.Supplies
                .ToList();



            return View(
                supplies);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var role =

                HttpContext.Session
                .GetString(
                    "Role");



            if (
                role != "Admin"
                &&
                role != "Owner")
            {
                return RedirectToAction(
                    "Index",
                    "Menu");
            }



            ViewBag.Suppliers =
                _context.Suppliers
                .ToList();

            ViewBag.Warehouses =
                _context.Warehouses
                .ToList();

            return View();
        }
        [HttpPost]
        public IActionResult Create(
        Supply model)
        {
            ModelState.Remove(
                "Supplier");

            ModelState.Remove(
                "Warehouse");

            ModelState.Remove(
                "User");

            ModelState.Remove(
                "SupplyItems");

            if (!ModelState.IsValid)
            {
                ViewBag.Suppliers =
                    _context.Suppliers
                    .ToList();

                ViewBag.Warehouses =
                    _context.Warehouses
                    .ToList();

                return View(model);
            }

            model.UserId = 1;

            model.Status =
            "Черновик";

            _context.Supplies
                .Add(model);

            _context.SaveChanges();

            return RedirectToAction(
                "Items",
                new
                {
                    id =
                    model.SupplyId
                });
        }
        [HttpGet]
        public IActionResult Items(
        int id)
        {
            ViewBag.Id =
                id;

            ViewBag.Products =

                _context.Products

                .Where(
                    x =>
                    x.Category
                    ==
                    "Материал")

                .ToList();
            ViewBag.Items =
           _context.SupplyItems
                .Where(
                  x =>
                  x.SupplyId
                  ==
                  id)

                 .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Items(
         SupplyItem model)
        {
            ModelState.Remove(
                "Product");

            ModelState.Remove(
                "Supply");

            if (
             model.Quantity <= 0
             ||
             model.Price <= 0
               )
            {
                TempData["Error"] =
                    "Позиция не добавлена. Укажите количество и цену.";

                return RedirectToAction(
                    "Items",

                    new
                    {
                        id =
                        model.SupplyId
                    });
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Id =
                    model.SupplyId;

                ViewBag.Products =
                    _context.Products
                    .ToList();

                return View(model);
            }

            var existingItem =
            _context.SupplyItems
            .FirstOrDefault(x =>

            x.SupplyId ==
            model.SupplyId

            &&

            x.ProductId ==
            model.ProductId
            );

            if (existingItem != null)
            {
                existingItem.Quantity +=
                    model.Quantity;

                existingItem.Price =
                    model.Price;
            }
            else
            {
                _context.SupplyItems
                    .Add(model);
            }

            _context.SaveChanges();

            return RedirectToAction(
                "Items",

                new
                {
                    id =
                    model.SupplyId
                });
        }
        [HttpPost]
        public IActionResult Complete(
        int id)
        {
            var supply =
                _context.Supplies
                .FirstOrDefault(
                    x =>
                    x.SupplyId
                    ==
                    id);

            if (supply == null)
            {
                TempData["Error"] =
                    "Документ не найден.";

                return RedirectToAction(
                    "Index");
            }



            bool hasItems =
                _context.SupplyItems
                .Any(
                    x =>
                    x.SupplyId
                    ==
                    id);

            if (!hasItems)
            {
                TempData.Remove(
                    "Success");

                TempData["Error"] =
                    "Нельзя провести пустую поставку.";

                return RedirectToAction(
                    "Items",

                    new
                    {
                        id
                    });
            }



            supply.Status =
                "Проведён";



            _context.SaveChanges();



            TempData.Remove(
                "Error");

            TempData["Success"] =
                "Поставка проведена";



            return RedirectToAction(
                "Create");
        }
        [HttpPost]
        public IActionResult Cancel(
        int id)
        {
            var supply =
                _context.Supplies
                .FirstOrDefault(
                    x =>
                    x.SupplyId
                    ==
                    id);

            if (
                supply
                ==
                null
            )
            {
                return RedirectToAction(
                    "Index");
            }

            bool hasItems =
                _context.SupplyItems
                .Any(
                    x =>
                    x.SupplyId
                    ==
                    id);

            if (hasItems)
            {
                TempData["Error"] =
                    "Нельзя отменить поставку с позициями.";

                return RedirectToAction(
                    "Items",

                    new
                    {
                        id =
                        id
                    });
            }

            _context.Supplies
                .Remove(
                    supply);

            _context.SaveChanges();

            TempData["Success"] =
                "Черновик удалён.";

            return RedirectToAction(
                "Index");
        }
    }
}