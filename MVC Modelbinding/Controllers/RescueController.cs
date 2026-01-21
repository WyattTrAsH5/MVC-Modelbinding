using Microsoft.AspNetCore.Mvc;
using MVC_Modelbinding.Models;

namespace MVC_Modelbinding.Controllers;

public class RescueController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(RescueDog p)
    {
        if (ModelState.IsValid)
        {
            // Add Product to database

            TempData["Message"] = $"{p.DogName} was added successfully!";
            //Redirect to dog listing
            return RedirectToAction("Index");
        }

        // Show web page error messages
        return View(p);
    }
}

