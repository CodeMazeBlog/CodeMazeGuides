using Microsoft.AspNetCore.Mvc;
using MvcFilters.Filters;
using MvcFilters.Models;

namespace MvcFilters.Controllers;

public class BooksController : Controller
{
    public IActionResult Create()
    {
        return View();
    }

    [ValidateModel]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([FromForm] Book book)
    {
        return Content($"Received: {book.Name}");
    }
}
