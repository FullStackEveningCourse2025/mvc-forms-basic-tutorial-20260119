using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mvc_forms_20260119.Models;

namespace mvc_forms_20260119.Controllers;

public class ContactController : Controller
{
    // Displays the empty form
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // Handles form submission
    [HttpPost]
    public IActionResult Submit1(ContactFormModel model)
    {
        // At this point, model is populated automatically
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(ContactFormModel model)
    {
        if (!ModelState.IsValid)
        {
            // Return the same form with validation messages
            return View("Index", model);
        }

        // Valid submission: show results page
        return View(model);
    }
}
