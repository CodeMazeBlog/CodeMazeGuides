using Microsoft.AspNetCore.Mvc;

namespace Routing.Controllers;

public class BooksController : Controller
{
    [Route("")]
    [Route("Home")]
    [Route("Home/Index")]
    public IActionResult Index()
    {
        return View();
    }

    [Route("Home/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        ViewBag.Id = id;
        return View();
    }

    [HttpGet("/books")]
    public IActionResult ListBooks()
    {
        return View();
    }

    [HttpPost("/books")]
    [ValidateAntiForgeryToken]
    public IActionResult CreateBook(string title)
    {
        return Content($"Created : {title}");
    }
}
