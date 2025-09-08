using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcProjectSessions.Models;

namespace MyMvcProjectSessions.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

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
    }
      

    private const string SessionName = "_Name";
    private const string SessionAge = "_Age";

    public IActionResult Index1()
    {
        HttpContext.Session.SetString(SessionName, "Akash");
        HttpContext.Session.SetInt32(SessionAge, 24);

        return View();

    }
    public IActionResult About()
    {
        ViewBag.Name = HttpContext.Session.GetString(SessionName);
        ViewBag.Age = HttpContext.Session.GetInt32(SessionAge);

        ViewData["Message"] = "Asp.Net Core!";
        return View();
    }

    public IActionResult Contact()
    {
        ViewData["Message"] = "Your Contact Page.";
        return View();
    }

   
}
