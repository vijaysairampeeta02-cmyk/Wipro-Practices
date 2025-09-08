using EcommerceMVC.Filters;
using EcommerceMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EcommerceMVC.Controllers
{
    [AuthFilter]
    public class HomeController : Controller
    {

        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product{Id=1, Name="Apple", Category="Fruit", Price=100, Image="apple.jpg"},
                new Product{Id=2, Name="Banana", Category="Fruit", Price=60, Image="banana.jpg"},
                new Product{Id=3, Name="Mango", Category="Fruit", Price=120, Image="mango.jpg"},
                new Product{Id=4, Name="Laptop", Category="Electronics", Price=60000, Image="laptop.jpg"},
                new Product{Id=5, Name="Mobile", Category="Electronics", Price=25000, Image="mobile.jpg"},
                new Product{Id=6, Name="Headphones", Category="Electronics", Price=2000, Image="headphones.jpg"},
                new Product{Id=7, Name="Shirt", Category="Clothes", Price=1500, Image="shirt.jpg"},
                new Product{Id=8, Name="Jeans", Category="Clothes", Price=2000, Image="jeans.jpg"},
            };
        }

        public IActionResult Index()
        {
           
            return View(GetProducts());
        }
    }
}
