using Microsoft.AspNetCore.Mvc;
using MvcFilters.Filters;

namespace MvcFilters.Controllers;

[CacheResource]
public class CachedController : Controller
{
    public IActionResult Index()
    {
        return Content("This content was generated at " + DateTime.Now);
    }
}
