using Microsoft.AspNetCore.Mvc;
using Mvc_Core_Wipro_1.Models;

namespace Mvc_Core_Wipro_1.Controllers
{
    public class EmployeeController : Controller
    {
      
        public IActionResult emp()
        {
            Employee e1 = new Employee {
                empid = 102,
                firstname = "vijay",
                lastname = "peeta",
                city = "vijayawada"

            };
            
            return View(e1);
        }

        public ActionResult viewdemo()
        {
            Employee e2 = new Employee
            {
                empid = 102,
                firstname = "Vaseem",
                lastname = "Shaik",
                city = "Banglore"

            };
            return View(e2);
        }

        public IActionResult create_employee()
        {
            return View();
        }

    }
}
