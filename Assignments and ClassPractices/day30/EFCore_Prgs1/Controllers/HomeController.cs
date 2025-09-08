using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EFCore_Prgs1.Models;

namespace EFCore_Prgs1.Controllers;

public class HomeController : Controller
{
    /*private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }*/

    private readonly CompanyContext _context;
    public HomeController(CompanyContext context)
    {
        _context = context;
    }
    // READ
    public IActionResult Index()
    {
        var customers = _context.Customers.ToList();
        return View(customers);
    }

        // CREATE
    [HttpPost]
    public IActionResult Create(Customer customer)
    {
        _context.Customers.Add(customer);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
 
    // UPDATE
    [HttpPost]
    public IActionResult Edit(Customer customer)
    {
        _context.Customers.Update(customer);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    
        // DELETE
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var customer = _context.Customers.Find(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}

