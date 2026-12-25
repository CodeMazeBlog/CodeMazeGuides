using Microsoft.AspNetCore.Mvc;

namespace Routing.Controllers;

public class BlogController : Controller
{
    [Route("blog/{*article}", Name = "blog")]
    public IActionResult Article(string? article)
    {
        return View("Article", article);
    }
}
