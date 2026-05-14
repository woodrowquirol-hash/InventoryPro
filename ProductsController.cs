using Microsoft.AspNetCore.Mvc;
using InventoryProMVC.Data;
using InventoryProMVC.Models;

namespace InventoryProMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // DASHBOARD + SEARCH + FILTER
        public IActionResult Index(string search, string category)
        {
            var products = _context.Products.ToList();

            // SEARCH
            if (!string.IsNullOrEmpty(search))
            {
                products = products
                    .Where(p => p.ProductName.Contains(search))
                    .ToList();
            }

            // CATEGORY FILTER
            if (!string.IsNullOrEmpty(category))
            {
                products = products
                    .Where(p => p.Category == category)
                    .ToList();
            }

            // DASHBOARD
            ViewBag.TotalProducts = products.Count;

            ViewBag.LowStock =
                products.Count(p => p.Stock <= 5);

            ViewBag.TotalValue =
                products.Sum(p => p.Price * p.Stock);

            // LOW STOCK LIST
            ViewBag.LowStockList = products
                .Where(p => p.Stock <= 5)
                .ToList();

            return View(products);
        }

        // CREATE PAGE
        public IActionResult Create()
        {
            ViewBag.Categories = GetCategories();

            return View();
        }

        // SAVE PRODUCT
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (string.IsNullOrEmpty(product.ProductName))
            {
                TempData["Error"] =
                    "Product name is required.";

                return RedirectToAction("Create");
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            TempData["Success"] =
                "Product added successfully.";

            return RedirectToAction("Index");
        }

        // EDIT PAGE
        public IActionResult Edit(int id)
        {
            ViewBag.Categories = GetCategories();

            var product = _context.Products.Find(id);

            return View(product);
        }

        // UPDATE PRODUCT
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();

            TempData["Success"] =
                "Product updated successfully.";

            return RedirectToAction("Index");
        }

        // DELETE WITH VALIDATION
      public IActionResult Delete(int id)
{
    var product = _context.Products.Find(id);

    if (product == null)
    {
        return NotFound();
    }

    _context.Products.Remove(product);
    _context.SaveChanges();

    TempData["Success"] = "Product deleted successfully.";

    return RedirectToAction("Index");
}

        // RESTOCK PAGE
        public IActionResult Restock(int id)
        {
            var product = _context.Products.Find(id);

            return View(product);
        }

        // SAVE RESTOCK
        [HttpPost]
        public IActionResult Restock(int id, int quantity)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                product.Stock += quantity;

                _context.Products.Update(product);
                _context.SaveChanges();

                TempData["Success"] =
                    "Stock updated successfully.";
            }

            return RedirectToAction("Index");
        }

        // CATEGORY LIST
        private List<string> GetCategories()
        {
            return new List<string>
            {
                "Food",
                "Drinks",
                "Electronics",
                "School Supplies",
                "Accessories"
            };
        }
    }
}