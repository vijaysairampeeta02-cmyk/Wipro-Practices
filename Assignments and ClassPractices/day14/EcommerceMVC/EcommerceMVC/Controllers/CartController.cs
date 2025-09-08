using EcommerceMVC.Filters;
using EcommerceMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceMVC.Controllers
{
    [AuthFilter]
    public class CartController : Controller
    {
        private static List<CartItem> cart = new();

        [HttpPost]
        public IActionResult AddToCart(int id, int qty)
        {
            var selected = HomeController.GetProducts().FirstOrDefault(p => p.Id == id);

            if (selected != null)
            {
                var existing = cart.FirstOrDefault(c => c.Product.Id == id);
                if (existing != null)
                    existing.Quantity += qty;
                else
                    cart.Add(new CartItem { Product = selected, Quantity = qty });
            }
            return RedirectToAction("Index");
        }

        public IActionResult Index() => View(cart);

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int qty)
        {
            var item = cart.FirstOrDefault(c => c.Product.Id == id);
            if (item != null) item.Quantity = qty;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            cart.RemoveAll(c => c.Product.Id == id);
            return RedirectToAction("Index");
        }

        public IActionResult Billing() => View(cart);
    }
}
