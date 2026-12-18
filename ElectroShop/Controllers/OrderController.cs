using System.Security.Claims;
using ElectroShop.Data;
using ElectroShop.Helpers;
using ElectroShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectroShop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> MyOrders()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var orders = await _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(orders);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartController.CartSessionKey) ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["Error"] = "Корзина пуста.";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(c => c.Total);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string shippingAddress)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartController.CartSessionKey) ?? new List<CartItem>();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            if (string.IsNullOrWhiteSpace(shippingAddress))
            {
                ViewBag.Error = "Укажите адрес доставки.";
                ViewBag.Cart = cart;
                ViewBag.Total = cart.Sum(c => c.Total);
                return View();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = new Order
            {
                UserId = userId,
                ShippingAddress = shippingAddress.Trim(),
                CreatedAt = DateTime.Now,
                Status = "Новый",
                TotalAmount = 0
            };

            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    ViewBag.Error = $"Недостаточно товара «{item.ProductName}» на складе.";
                    ViewBag.Cart = cart;
                    ViewBag.Total = cart.Sum(c => c.Total);
                    return View();
                }

                product.StockQuantity -= item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                order.TotalAmount += product.Price * item.Quantity;
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CartController.CartSessionKey);
            TempData["Success"] = $"Заказ №{order.Id} успешно оформлен!";
            return RedirectToAction("MyOrders");
        }
    }
}