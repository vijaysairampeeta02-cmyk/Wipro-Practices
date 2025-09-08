using Microsoft.AspNetCore.Mvc;
using MvcUserApp.Models;

namespace MvcUserApp.Controllers
{
    public class UserController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                return View("Details", user);
            }
            return View(user);
        }
    }
}
