using Microsoft.AspNetCore.Mvc;

namespace EcommerceMVC.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "vijay" && password == "1234")  // simple validation
            {
                HttpContext.Session.SetString("username", username);
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Message = "Invalid Login";
            return View();
        }
    }
}
