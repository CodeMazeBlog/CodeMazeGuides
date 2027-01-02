using Microsoft.AspNetCore.Mvc;
using StateManagement.Models;

namespace StateManagement.Controllers;

public class WelcomeController : Controller
{
    // in a real application, this is the id of the user who is logged in
    private const int CurrentUserId = 101;

    public IActionResult Index()
    {
        HttpContext.Session.SetString("Name", "John");
        HttpContext.Session.SetInt32("Age", 32);

        return View();
    }

    public IActionResult Get()
    {
        User newUser = new User()
        {
            Name = HttpContext.Session.GetString("Name"),
            Age = HttpContext.Session.GetInt32("Age")
        };

        return View(newUser);
    }

    public IActionResult GetQueryString(string? name, int? age)
    {
        User newUser = new User()
        {
            Name = name,
            Age = age
        };
        return View(newUser);
    }

    [HttpGet]
    public IActionResult SetHiddenFieldValue()
    {
        User newUser = new User()
        {
            Id = CurrentUserId,
            Name = "John",
            Age = 31
        };
        return View(newUser);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetHiddenFieldValue(IFormCollection keyValues)
    {
        var id = keyValues["Id"].ToString();

        if (id != CurrentUserId.ToString())
        {
            return BadRequest("The user id is not valid.");
        }

        return Content($"User Id : {id}");
    }
}
