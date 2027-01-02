using Microsoft.AspNetCore.Mvc;

namespace StateManagement.Controllers;

public class TempDataController : Controller
{
    public IActionResult First()
    {
        TempData["UserId"] = 101;
        return View();
    }

    public IActionResult Second()
    {
        return View();
    }

    public IActionResult Third()
    {
        return View();
    }
}
