using Microsoft.AspNetCore.Mvc;

namespace Registration.Controllers
{
    public class RegistrationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult registrations_demo ()
        {
            if (ModelState.IsValid)
            {
                
                ViewBag.Message = "Employee registered successfully!";
                return RedirectToAction();
            }
            return View();
        }
    }
}
