using ElectroShop.Data;
using ElectroShop.Helpers;
using ElectroShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElectroShop.Controllers
{
    public class CartController : Controller
    {
        public const string CartSessionKey = "ElectroShopCart";
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null || product.StockQuantity <= 0)
            {
                TempData["Error"] = "Товар временно отсутствует в наличии.";
                return RedirectToAction("Index", "Catalog");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var existing = cart.FirstOrDefault(c => c.ProductId == productId);

            if (existing != null)
            {
                if (existing.Quantity + quantity <= product.StockQuantity)
                    existing.Quantity += quantity;
                else
                    TempData["Error"] = $"Доступно только {product.StockQuantity} шт.";
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = Math.Min(quantity, product.StockQuantity),
                    ImageUrl = product.ImageUrl
                });
            }

            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            TempData["Success"] = $"«{product.Name}» добавлен в корзину.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    var product = await _context.Products.FindAsync(productId);
                    if (product != null && quantity <= product.StockQuantity)
                        item.Quantity = quantity;
                    else
                        TempData["Error"] = "Недостаточно товара на складе.";
                }

                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            cart.RemoveAll(c => c.ProductId == productId);
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            return RedirectToAction("Index");
        }
    }
}