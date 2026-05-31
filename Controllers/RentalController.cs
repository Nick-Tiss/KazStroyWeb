using KazStroyWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Controllers
{
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalController(
            ApplicationDbContext context)
        {
            _context =
                context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Clients =
                _context.Clients
                .ToList();

            var role =

                HttpContext.Session
                .GetString(
                    "Role");



            if (
                role?.ToLower()
                ==
                "operator")
            {
                var warehouseId =

                    HttpContext.Session
                    .GetInt32(
                        "WarehouseId");



                ViewBag.Equipment =

                    _context.Equipment

                    .Include(
                        x =>
                        x.Product)

                    .Where(
                        x =>
                        x.Status
                        ==
                        "На складе"

                        &&

                        x.WarehouseId
                        ==
                        warehouseId)

                    .ToList();
            }
            else
            {
                ViewBag.Equipment =

                    _context.Equipment

                    .Include(
                        x =>
                        x.Product)

                    .Where(
                        x =>
                        x.Status
                        ==
                        "На складе")

                    .ToList();
            }

            return View();
        }
        [HttpPost]
        public IActionResult Create(
        Rental model)
        {
            ModelState.Remove(
                "Client");

            ModelState.Remove(
                "Equipment");

            ModelState.Remove(
                "User");

            if (
            model.RentalEndDate
            <
            model.RentalStartDate
            )
            {
                TempData["Error"] =
                    "Дата окончания не может быть раньше даты начала.";

                ViewBag.Clients =
                    _context.Clients
                    .ToList();

                ViewBag.Equipment =
                    _context.Equipment

                    .Include(
                        x => x.Product)

                    .Where(
                        x =>
                        x.Status
                        ==
                        "На складе")

                    .ToList();

                return View(
                    model);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Clients =
                    _context.Clients
                    .ToList();

                ViewBag.Equipment =
             _context.Equipment

             .Where(
             x =>
             x.Status
             ==
             "На складе")

            .ToList();

                return View(
                    model);
            }

            model.UserId =
                1;

            _context.Rentals
                .Add(
                    model);



            var equipment =
                _context.Equipment
                .First(
                    x =>
                    x.EquipmentId
                    ==
                    model.EquipmentId);

            equipment.Status =
                "В аренде";



            _context.SaveChanges();

            equipment =
            _context.Equipment

            .Include(
            x => x.Product)

            .First(
            x =>
            x.EquipmentId
            ==
            model.EquipmentId);

            TempData["Success"] =

            $@"Оборудование передано в аренду

            {equipment.Product.ProductName}

            Серийный № {equipment.SerialNumber}";

            return RedirectToAction(
                "Create");
        }
        public IActionResult List()
        {
            var rentals =

                _context.Rentals

                .Include(
                    x => x.Client)

                .Include(
                    x => x.Equipment)

                    .ThenInclude(
                        x => x.Product)

                .Where(
                    x =>
                    x.ReturnDate
                    ==
                    null)

                .ToList();

            return View(
                rentals);
        }
        [HttpPost]
        public IActionResult Return(
            int id)
        {
            var rental =

                _context.Rentals

                .Include(
                    x => x.Equipment)

                .FirstOrDefault(
                    x =>
                    x.RentalId
                    ==
                    id);



            if (rental == null)
            {
                return RedirectToAction(
                    "List");
            }



            rental.Equipment.Status =
                "На складе";



            rental.ReturnDate =

                DateOnly.FromDateTime(
                    DateTime.Now);



            _context.SaveChanges();



            TempData["Success"] =
                "Оборудование возвращено";



            return RedirectToAction(
                "List");
        }
    }
}