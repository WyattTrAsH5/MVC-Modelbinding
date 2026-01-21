using Microsoft.AspNetCore.Mvc;

namespace MVC_Modelbinding.Controllers;

public class RescueController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Create()
    {
        return View();
    }
}

