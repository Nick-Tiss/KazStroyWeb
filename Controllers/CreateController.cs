using KazStroyWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Controllers
{
    public class CreateController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CreateController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ProductMenu()
        {
            return View(
                "~/Views/Create/PRODUCT/ProductMenu.cshtml");
        }

        public IActionResult ProductList()
        {
            var products =
                _context.Products
                .ToList();

            return View(
        "~/Views/Create/PRODUCT/ProductList.cshtml",
        products);
        }

        [HttpGet]
        public IActionResult Product()
        {
            return View(
                "~/Views/Create/PRODUCT/Product.cshtml");
        }

        [HttpPost]
        public IActionResult Product(Product model)
        {
            if (!ModelState.IsValid)
                return View(
          "~/Views/Create/PRODUCT/Product.cshtml",
            model);

            _context.Products.Add(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Товар успешно создан";

            return RedirectToAction(
                "Product");
        }
        [HttpGet]
        public IActionResult EditProduct(
        int id)
        {
            var product =
                _context.Products
                .FirstOrDefault(
                    x =>
                    x.ProductId == id);

            if (product == null)
                return NotFound();

            return View(
         "~/Views/Create/PRODUCT/EditProduct.cshtml",
         product);
        }
        [HttpPost]
        public IActionResult DeleteProduct(
        int id)
        {
            var product =
                _context.Products
                .FirstOrDefault(
                    x =>
                    x.ProductId == id);

            if (product == null)
                return NotFound();

            _context.Products
                .Remove(product);

            _context.SaveChanges();

            TempData["Success"] =
                "Товар удалён";

            return RedirectToAction(
                "ProductList");
        }

        [HttpPost]
        public IActionResult EditProduct(
            Product model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Products
                .Update(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Товар изменён";

            return RedirectToAction(
                "ProductList");
        }

        public IActionResult SupplierMenu()
        {
            return View(
                "~/Views/Create/SUPPLIER/SupplierMenu.cshtml");
        }

        [HttpGet]
        public IActionResult Supplier()
        {
            return View(
                "~/Views/Create/SUPPLIER/Supplier.cshtml");
        }

        [HttpPost]
        public IActionResult Supplier(Supplier model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Views/Create/SUPPLIER/Supplier.cshtml",
                    model);
            }

            _context.Suppliers.Add(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Поставщик успешно создан";

            return RedirectToAction(
                "Supplier");
        }
        public IActionResult SupplierList()
        {
            var suppliers =
                _context.Suppliers
                .ToList();

            return View(
                "~/Views/Create/SUPPLIER/SupplierList.cshtml",
                suppliers);
        }
        [HttpGet]
        public IActionResult EditSupplier(
        int id)
        {
            var supplier =
                _context.Suppliers
                .FirstOrDefault(
                    x =>
                    x.SupplierId == id);

            if (supplier == null)
                return NotFound();

            return View(
         "~/Views/Create/SUPPLIER/EditSupplier.cshtml",
         supplier);
        }


        [HttpPost]
        public IActionResult EditSupplier(
            Supplier model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Views/Create/SUPPLIER/EditSupplier.cshtml",
                    model);
            }

            _context.Suppliers
                .Update(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Поставщик изменён";

            return RedirectToAction(
                "SupplierList");
        }


        [HttpPost]
        public IActionResult DeleteSupplier(
            int id)
        {
            var supplier =
                _context.Suppliers
                .FirstOrDefault(
                    x =>
                    x.SupplierId == id);

            if (supplier == null)
                return NotFound();

            _context.Suppliers
                .Remove(supplier);

            _context.SaveChanges();

            TempData["Success"] =
                "Поставщик удалён";

            return RedirectToAction(
                "SupplierList");
        }
        public IActionResult ClientMenu()
        {
            return View(
                "~/Views/Create/CLIENT/ClientMenu.cshtml");
        }

        [HttpGet]
        public IActionResult Client()
        {
            return View(
                "~/Views/Create/CLIENT/Client.cshtml");
        }

        [HttpPost]
        public IActionResult Client(Client model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Views/Create/CLIENT/Client.cshtml",
                    model);
            }

            _context.Clients.Add(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Клиент успешно создан";

            return RedirectToAction(
                "Client");
        }
        public IActionResult ClientList()
        {
            var clients =
                _context.Clients
                .ToList();

            return View(
        "~/Views/Create/CLIENT/ClientList.cshtml",
        clients);
        }


        [HttpGet]
        public IActionResult EditClient(
            int id)
        {
            var client =
                _context.Clients
                .FirstOrDefault(
                    x =>
                    x.ClientId == id);

            if (client == null)
                return NotFound();

            return View(
         "~/Views/Create/CLIENT/EditClient.cshtml",
         client);
        }


        [HttpPost]
        public IActionResult EditClient(
            Client model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Views/Create/CLIENT/ClientMenu.cshtml",
                    model);
            }

            _context.Clients
                .Update(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Клиент изменён";

            return RedirectToAction(
                "ClientList");
        }


        [HttpPost]
        public IActionResult DeleteClient(
            int id)
        {
            var client =
                _context.Clients
                .FirstOrDefault(
                    x =>
                    x.ClientId == id);

            if (client == null)
                return NotFound();

            _context.Clients
                .Remove(client);

            _context.SaveChanges();

            TempData["Success"] =
                "Клиент удалён";

            return RedirectToAction(
                "ClientList");
        }
        public IActionResult WarehouseMenu()
        {
            return View(
                "~/Views/Create/WAREHOUSE/WarehouseMenu.cshtml");
        }

        [HttpGet]
        public IActionResult Warehouse()
        {
            return View(
                "~/Views/Create/WAREHOUSE/Warehouse.cshtml");
        }

        [HttpPost]
        public IActionResult Warehouse(Warehouse model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Views/Create/WAREHOUSE/Warehouse.cshtml",
                    model);
            }

            _context.Warehouses.Add(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Склад успешно создан";

            return RedirectToAction(
                "Warehouse");
        }
        public IActionResult WarehouseList()
        {
            var warehouses =
                _context.Warehouses
                .ToList();

            return View(
        "~/Views/Create/WAREHOUSE/WarehouseList.cshtml",
        warehouses);
        }


        [HttpGet]
        public IActionResult EditWarehouse(
            int id)
        {
            var warehouse =
                _context.Warehouses
                .FirstOrDefault(
                    x =>
                    x.WarehouseId == id);

            if (warehouse == null)
                return NotFound();

            return View(
         "~/Views/Create/WAREHOUSE/EditWarehouse.cshtml",
         warehouse);
        }


        [HttpPost]
        public IActionResult EditWarehouse(
            Warehouse model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Warehouses
                .Update(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Склад изменён";

            return RedirectToAction(
                "WarehouseList");
        }


        [HttpPost]
        public IActionResult DeleteWarehouse(
            int id)
        {
            var warehouse =
                _context.Warehouses
                .FirstOrDefault(
                    x =>
                    x.WarehouseId == id);

            if (warehouse == null)
                return NotFound();

            _context.Warehouses
                .Remove(warehouse);

            _context.SaveChanges();

            TempData["Success"] =
                "Склад удалён";

            return RedirectToAction(
                "WarehouseList");
        }
        public IActionResult EquipmentMenu()
        {
            return View(
                "~/Views/Create/EQUIPMENT/EquipmentMenu.cshtml");
        }

        [HttpGet]
        public IActionResult Equipment()
        {
            ViewBag.Products =

                _context.Products

                .Where(
                    x =>
                    x.Category
                    ==
                    "Оборудование")

                .ToList();



            ViewBag.Warehouses =
                _context.Warehouses
                .ToList();



            return View(
                "~/Views/Create/EQUIPMENT/Equipment.cshtml");
        }

        [HttpPost]
        public IActionResult Equipment(
        Equipment model)
        {
            ModelState.Remove(
                "Product");

            ModelState.Remove(
                "Warehouse");

            ModelState.Remove(
                "Rentals");

            var product =

                _context.Products

                .FirstOrDefault(
                    x =>
                    x.ProductId
                    ==
                    model.ProductId);



            if (
                product == null
                ||
                product.Category
                !=
                "Оборудование")
            {
                TempData["Error"] =
                    "Можно выбрать только оборудование.";

                ViewBag.Products =

                    _context.Products

                    .Where(
                        x =>
                        x.Category
                        ==
                        "Оборудование")

                    .ToList();



                ViewBag.Warehouses =
                    _context.Warehouses
                    .ToList();



                return View(
                    "~/Views/Create/EQUIPMENT/Equipment.cshtml",
                    model);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Products =

                    _context.Products

                    .Where(
                        x =>
                        x.Category
                        ==
                        "Оборудование")

                    .ToList();
                ViewBag.Warehouses =
                    _context.Warehouses
                    .ToList();

                return View(
        "~/Views/Create/EQUIPMENT/Equipment.cshtml",
        model);
            }

            model.Status =
            "На складе";

            _context.Equipment
                .Add(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Оборудование создано";

            return RedirectToAction(
                "Equipment");
        }
        public IActionResult EquipmentList()
        {
            var equipment =

                _context.Equipment

                .Include(
                    x => x.Product)

                .Include(
                    x => x.Warehouse)

                .ToList();
            return View(
        "~/Views/Create/EQUIPMENT/EquipmentList.cshtml",
        equipment);
        }


        [HttpGet]
        public IActionResult EditEquipment(
            int id)
        {
            var equipment =
                _context.Equipment
                .FirstOrDefault(
                    x =>
                    x.EquipmentId == id);

            if (equipment == null)
                return NotFound();

            ViewBag.Products =

                _context.Products

                .Where(
                    x =>
                    x.Category
                    ==
                    "Оборудование")

                .ToList();
            ViewBag.Warehouses =
                _context.Warehouses
                .ToList();

            return View(
         "~/Views/Create/EQUIPMENT/EditEquipment.cshtml",
         equipment);
        }


        [HttpPost]
        public IActionResult EditEquipment(
            Equipment model)
        {
            ModelState.Remove(
                "Product");

            ModelState.Remove(
                "Warehouse");

            ModelState.Remove(
                "Rentals");

            var product =

                _context.Products

                .FirstOrDefault(
                    x =>
                    x.ProductId
                    ==
                    model.ProductId);



            if (
                product == null
                ||
                product.Category
                !=
                "Оборудование")
            {
                TempData["Error"] =
                    "Можно выбрать только оборудование.";

                return RedirectToAction(
                    "EditEquipment",
                    new
                    {
                        id =
                        model.EquipmentId
                    });
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Products =

                    _context.Products

                    .Where(
                        x =>
                        x.Category
                        ==
                        "Оборудование")

                    .ToList();



                ViewBag.Warehouses =
                    _context.Warehouses
                    .ToList();



                return View(
                    "~/Views/Create/EQUIPMENT/EditEquipment.cshtml",
                    model);
            }

            _context.Equipment
                .Update(model);

            _context.SaveChanges();

            TempData["Success"] =
                "Оборудование изменено";

            return RedirectToAction(
                "EquipmentList");
        }


        [HttpPost]
        public IActionResult DeleteEquipment(
            int id)
        {
            var equipment =
                _context.Equipment
                .FirstOrDefault(
                    x =>
                    x.EquipmentId == id);

            if (equipment == null)
                return NotFound();

            _context.Equipment
                .Remove(equipment);

            _context.SaveChanges();

            TempData["Success"] =
                "Оборудование удалено";

            return RedirectToAction(
                "EquipmentList");
        }
    }
}