using Microsoft.AspNetCore.Mvc;
using WorkingWithDI.Models;

namespace WorkingWithDI.Controllers;

public class BooksController : Controller
{
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        // Saving the book goes here.
        return Content($"Received: {book.Title}, {book.Genre}");
    }
}
