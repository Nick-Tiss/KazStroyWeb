using KazStroyWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace KazStroyWeb.Controllers
{
    public class SaleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SaleController(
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
                role ==
                "Operator")
            {
                


                var warehouseId =

                    HttpContext.Session
                    .GetInt32(
                        "WarehouseId");



                ViewBag.Warehouses =

                    _context.Warehouses
                    .Where(
                        x =>
                        x.WarehouseId
                        ==
                        warehouseId)
                    .ToList();
            }
            else
            {
                ViewBag.Warehouses =

                    _context.Warehouses
                    .ToList();
            }

            return View();
        }
        [HttpPost]
        public IActionResult Create(
            Sale model)
        {
            ModelState.Remove(
                "Client");

            ModelState.Remove(
                "Warehouse");

            ModelState.Remove(
                "User");

            ModelState.Remove(
                "SaleItems");



            if (!ModelState.IsValid)
            {
                ViewBag.Clients =
                    _context.Clients
                    .ToList();

                ViewBag.Warehouses =
                    _context.Warehouses
                    .ToList();

                return View(
                    model);
            }



            model.UserId =
                1;

            model.Status =
            "Черновик";

            _context.Sales
            .Add(
            model);

            _context.SaveChanges();



            var id =
            model.SaleId;



            return RedirectToAction(
            "Items",

            new
            {
                id =
            id
            });
        }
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

            _context.SaleItems

            .Where(
            x =>
            x.SaleId
            ==
            id)

            .Select(
            x =>
            new
            {
                Product =
            x.Product,

                Quantity =
            x.Quantity,

                Price =
            x.Price
            })

            .ToList();

            return View();
        }
        [HttpPost]
        public IActionResult Items(
        SaleItem model)
        {
            ModelState.Remove(
                "Sale");

            ModelState.Remove(
                "Product");

            ModelState.Remove(
                  "Price");

            if (
            model.ProductId <= 0
            ||
            model.Quantity <= 0
            )
            {
                TempData["Error"] =
                    "Заполните все поля.";

                return RedirectToAction(
                    "Items",

                    new
                    {
                        id =
                        model.SaleId
                    });
            }

            model.Price =

           _context.Products

           .First(
            x =>
            x.ProductId
            ==
            model.ProductId)

           .SalePrice;

            var warehouseId =

            _context.Sales

            .Where(
            x =>
            x.SaleId
            ==
            model.SaleId)

            .Select(
            x =>
            x.WarehouseId)

            .First();




            var supply =

            _context.SupplyItems

            .Where(
            x =>

            x.ProductId
            ==
            model.ProductId

            &&

            x.Supply.WarehouseId
            ==
            warehouseId

            &&

            x.Supply.Status
            ==
            "Проведён")

            .Sum(
            x =>
            (decimal?)
            x.Quantity)

            ?? 0;




            var soldCompleted =

            _context.SaleItems

            .Where(
            x =>

            x.ProductId
            ==
            model.ProductId

            &&

            x.Sale.WarehouseId
            ==
            warehouseId

            &&

            x.Sale.Status
            ==
            "Проведён")

            .Sum(
            x =>
            (decimal?)
            x.Quantity)

            ?? 0;




            var soldCurrent =

            _context.SaleItems

            .Where(
            x =>

            x.ProductId
            ==
            model.ProductId

            &&

            x.SaleId
            ==
            model.SaleId)

            .Sum(
            x =>
            (decimal?)
            x.Quantity)

            ?? 0;




            var available =

            supply
            -
            soldCompleted
            -
            soldCurrent;



            if (
            available
            <
            model.Quantity
            )
            {
                var warehouse =

                _context.Warehouses

                .First(
                x =>
                x.WarehouseId
                ==
                warehouseId);



                TempData["Error"] =

                available
                ==
                0

                ?

                $"На складе {warehouse.WarehouseName} отсутствует данный товар"

                :

                $"На складе {warehouse.WarehouseName} доступно только {available}";



                return RedirectToAction(
                    "Items",

                    new
                    {
                        id =
                        model.SaleId
                    });
            }

            _context.SaleItems
                .Add(
                    model);

            _context.SaveChanges();



            TempData["Success"] =
                "Позиция добавлена";



            return RedirectToAction(
                "Items",

                new
                {
                    id =
                    model.SaleId
                });
        }
        [HttpPost]
        public IActionResult Complete(
        int id)
        {
            var sale =

                _context.Sales

                .FirstOrDefault(
                    x =>
                    x.SaleId
                    ==
                    id);



            if (
                sale
                ==
                null)
            {
                TempData["Error"] =
                    "Продажа не найдена";

                return RedirectToAction(
                    "Create");
            }



            bool hasItems =

                _context.SaleItems

                .Any(
                    x =>
                    x.SaleId
                    ==
                    id);



            if (
                !hasItems)
            {
                TempData["Error"] =
                    "Нельзя провести пустую продажу";

                return RedirectToAction(
                    "Items",

                    new
                    {
                        id
                    });
            }



            sale.Status =
                "Проведён";



            _context.SaveChanges();



            TempData["Success"] =
                "Продажа проведена";



            return RedirectToAction(
                "Create");
        }

        [HttpPost]
        public IActionResult Cancel(
        int id)
        {
            var items =

                _context.SaleItems

                .Where(
                    x =>
                    x.SaleId
                    ==
                    id)

                .ToList();



            _context.SaleItems
                .RemoveRange(
                    items);




            var sale =

                _context.Sales

                .FirstOrDefault(
                    x =>
                    x.SaleId
                    ==
                    id);



            if (
                sale
                !=
                null)
            {
                _context.Sales
                    .Remove(
                        sale);
            }




            _context.SaveChanges();




            TempData["Success"] =
                "Продажа отменена";



            return RedirectToAction(
                "Create");
        }
    }
}