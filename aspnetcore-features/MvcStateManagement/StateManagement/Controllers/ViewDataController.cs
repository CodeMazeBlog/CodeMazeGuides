using Microsoft.AspNetCore.Mvc;

namespace StateManagement.Controllers;

public class ViewDataController : Controller
{
    public IActionResult Index()
    {
        ViewData["UserId"] = 101;
        return View();
    }
}
