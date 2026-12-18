using ElectroShop.Data;
using ElectroShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectroShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ProductsCount = await _context.Products.CountAsync();
            ViewBag.OrdersCount = await _context.Orders.CountAsync();
            ViewBag.UsersCount = await _context.Users.CountAsync();
            ViewBag.Revenue = await _context.Orders
                .Where(o => o.Status != "Отменён")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            return View();
        }

        // === Товары ===
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Id)
                .AsNoTracking()
                .ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(new Product());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(product.ImageUrl))
                    product.ImageUrl = "https://placehold.co/400x300/1e293b/ffffff?text=ElectroShop";

                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Товар добавлен.";
                return RedirectToAction("Products");
            }

            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Товар обновлён.";
                return RedirectToAction("Products");
            }

            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Товар удалён.";
            }
            return RedirectToAction("Products");
        }

        // === Заказы ===
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var allowed = new[] { "Новый", "В обработке", "Доставлен", "Отменён" };
            var order = await _context.Orders.FindAsync(orderId);

            if (order != null && allowed.Contains(status))
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Статус заказа №{orderId} изменён на «{status}».";
            }

            return RedirectToAction("Orders");
        }
    }
}