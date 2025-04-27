using EcommerceApp.Data;
using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        public IActionResult AddCartItem(int id)
        {
            Product product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            Cart cart = GetCart();
            cart.AddCartItem(product);
            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public IActionResult RemoveCartItem(int id)
        {
            Product product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            Cart cart = GetCart();
            cart.RemoveCartItem(product);
            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public IActionResult SubtractQuantity(int id)
        {
            Product product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            Cart cart = GetCart();
            cart.UpdateQuantity(product, -1);
            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public Cart GetCart() => HttpContext.Session.Get<Cart>("cart") ?? new Cart();

        public void SaveCart(Cart cart) => HttpContext.Session.Set<Cart>("cart", cart);
    }
}
