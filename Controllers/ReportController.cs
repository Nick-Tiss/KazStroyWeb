using KazStroyWeb.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Controllers
{
    public class ReportController
        : Controller
    {
        private readonly ApplicationDbContext
            _context;

        public ReportController(
            ApplicationDbContext context)
        {
            _context =
                context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Stock()
        {
            var products =

                _context.Products

                   .Where(
                    x =>
                    x.Category
                    ==
                    "Материал")

                .Select(
                    p =>
                    new
                    {
                        Name =
                        p.ProductName,

                        Supply =

                        _context.SupplyItems

                        .Where(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.Supply.Status
                            ==
                            "Проведён")

                        .Sum(
                            x =>
                            (decimal?)
                            x.Quantity)

                        ?? 0,



                        Sale =

                        _context.SaleItems

                        .Where(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.Sale.Status
                            ==
                            "Проведён")

                        .Sum(
                            x =>
                            (decimal?)
                            x.Quantity)

                        ?? 0
                    })

                .ToList()

                .Select(
                    x =>
                    new
                    {
                        x.Name,

                        x.Supply,

                        x.Sale,

                        Balance =
                        x.Supply
                        -
                        x.Sale
                    })

                .ToList();





            var equipment =

                _context.Products

                .Where(
                    x =>
                    x.Category
                    ==
                    "Оборудование")

                .Select(
                    p =>
                    new
                    {
                        Name =
                        p.ProductName,



                        Total =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId),



                        Rent =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.Status
                            ==
                            "В аренде")
                    })

                .ToList()

                .Select(
                    x =>
                    new
                    {
                        x.Name,

                        Total =
                        x.Total,

                        Rent =
                        x.Rent,

                        Warehouse =
                        x.Total
                        -
                        x.Rent
                    })

                .ToList();



            ViewBag.Equipment =
                equipment;



            return View(
                products);
        }

        public IActionResult EquipmentStock()
        {
            var report =

                _context.Products

                .Where(
                    x =>
                    x.Category
                    ==
                    "Оборудование")

                .Select(
                    p =>
                    new
                    {
                        Product =
                        p.ProductName,



                        Total =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId),



                        InRental =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.Status
                            ==
                            "В аренде"),



                        InStock =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.Status
                            ==
                            "На складе")
                    })

                .ToList();



            return View(
                report);
        }
        public IActionResult Warehouse()
        {
            ViewBag.Warehouses =
                _context.Warehouses
                .ToList();

            return View();
        }
        public IActionResult WarehouseReport(
            int id)
        {
            var warehouse =

                _context.Warehouses

                .FirstOrDefault(
                    x =>
                    x.WarehouseId
                    ==
                    id);


            if (warehouse == null)
            {
                return RedirectToAction(
                    "Warehouse");
            }


            ViewBag.Warehouse =
                warehouse.WarehouseName;



            // МАТЕРИАЛЫ

            var materials =

                _context.Products

                .Where(
                    p =>

                        !_context.Equipment.Any(
                         e =>
                         e.ProductId
                         ==
                         p.ProductId))
                .Select(
                    p =>
                    new
                    {
                        Product =
                        p.ProductName,



                        Quantity =

                        (

                            _context.SupplyItems

                            .Where(
                                x =>
                                x.ProductId
                                ==
                                p.ProductId

                                &&

                                x.Supply.WarehouseId
                                ==
                                id

                                &&

                                x.Supply.Status
                                ==
                                "Проведён")

                            .Sum(
                                x =>
                                (decimal?)
                                x.Quantity)

                            ?? 0

                        )

                        -

                        (

                            _context.SaleItems

                            .Where(
                                x =>
                                x.ProductId
                                ==
                                p.ProductId

                                &&

                                x.Sale.WarehouseId
                                ==
                                id

                                &&

                                x.Sale.Status
                                ==
                                "Проведён")

                            .Sum(
                                x =>
                                (decimal?)
                                x.Quantity)

                            ?? 0
                        )
                    })

                .Where(
                    x =>
                    x.Quantity
                    >
                    0)

                .ToList();



            // ОБОРУДОВАНИЕ

            var equipment =

                _context.Products

                .Where(
                    p =>

                    _context.Equipment.Any(
                        e =>
                        e.ProductId
                        ==
                        p.ProductId

                        &&

                        e.WarehouseId
                        ==
                        id))

                .Select(
                    p =>
                    new
                    {
                        Product =
                        p.ProductName,



                        Total =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.WarehouseId
                            ==
                            id),



                        InRental =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.WarehouseId
                            ==
                            id

                            &&

                            x.Status
                            ==
                            "В аренде"),



                        InStock =

                        _context.Equipment

                        .Count(
                            x =>
                            x.ProductId
                            ==
                            p.ProductId

                            &&

                            x.WarehouseId
                            ==
                            id

                            &&

                            x.Status
                            ==
                            "На складе")
                    })

                .ToList();



            ViewBag.Materials =
                materials;



            ViewBag.Equipment =
                equipment;



            return View();
        }
        public IActionResult RentalReport()
        {
            var role =

                HttpContext.Session
                .GetString(
                    "Role");



            var warehouseId =

                HttpContext.Session
                .GetInt32(
                    "WarehouseId");



            var rentals =

                _context.Rentals

                .Include(
                    x => x.Client)

                .Include(
                    x => x.Equipment)

                    .ThenInclude(
                        x => x.Product)

                .Include(
                    x => x.Equipment)

                    .ThenInclude(
                        x => x.Warehouse)

                .AsQueryable();



            if (
                role?.ToLower()
                ==
                "operator")
            {
                rentals =

                    rentals.Where(
                        x =>

                        x.Equipment.WarehouseId
                        ==
                        warehouseId);
            }



            var report =

                rentals

                .OrderByDescending(
                    x => x.RentalStartDate)

                .Select(
                    x =>
                    new
                    {
                        Client =
                        x.Client.ClientName,



                        Product =
                        x.Equipment.Product.ProductName,



                        Serial =
                        x.Equipment.SerialNumber,



                        Warehouse =
                        x.Equipment.Warehouse.WarehouseName,



                        StartDate =
                        x.RentalStartDate,



                        EndDate =
                        x.RentalEndDate,



                        ReturnDate =
                        x.ReturnDate,



                        Status =

                        x.ReturnDate == null

                        ?

                        "Активна"

                        :

                        "Завершена"
                    })

                .ToList();



            return View(
                report);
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
                    "RentalReport",
                    "Report");
            }



            rental.Equipment.Status =
                "На складе";



            rental.RentalEndDate =

                DateOnly.FromDateTime(
                    DateTime.Now);

            rental.ReturnDate =

                DateOnly.FromDateTime(
                    DateTime.Now);

            _context.SaveChanges();



            TempData["Success"] =
                "Оборудование возвращено";



            return RedirectToAction(
                "RentalReport",
                "Report");
        }

        public IActionResult SalesReport()
        {
            var report =

                _context.Sales

                .Include(
                    x => x.Client)

                .Include(
                    x => x.Warehouse)

                .Include(
                    x => x.SaleItems)

                .Where(
                    x =>
                    x.Status
                    ==
                    "Проведён")

                .OrderByDescending(
                    x =>
                    x.SaleDate)

                .Select(
                    x =>
                    new
                    {
                        SaleId =
                        x.SaleId,

                        Date =
                        x.SaleDate,

                        Client =
                        x.Client.ClientName,

                        Warehouse =
                        x.Warehouse.WarehouseName,

                        Total =

                        x.SaleItems.Sum(
                            i =>
                            i.Quantity
                            *
                            i.Price)
                    })

                .ToList();

            return View(report);
        }

        public IActionResult SaleDetails(
         int id)
        {
            var sale =

                _context.Sales

                .Include(
                    x => x.Client)

                .Include(
                    x => x.Warehouse)

                .Include(
                    x => x.SaleItems)

                .ThenInclude(
                    x => x.Product)

                .FirstOrDefault(
                    x =>
                    x.SaleId
                    ==
                    id);

            if (sale == null)
            {
                return RedirectToAction(
                    "SalesReport");
            }

            return View(sale);
        }
    }
}