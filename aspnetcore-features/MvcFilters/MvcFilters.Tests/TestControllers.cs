using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MvcFilters.Filters;

namespace MvcFilters.Tests;

// Writes down every filter method that runs.
public class TraceFilter(List<string> trace) : IAuthorizationFilter, IResourceFilter, IActionFilter, IExceptionFilter, IResultFilter
{
    public void OnAuthorization(AuthorizationFilterContext context) => trace.Add(nameof(OnAuthorization));

    public void OnResourceExecuting(ResourceExecutingContext context) => trace.Add(nameof(OnResourceExecuting));

    public void OnResourceExecuted(ResourceExecutedContext context) => trace.Add(nameof(OnResourceExecuted));

    public void OnActionExecuting(ActionExecutingContext context) => trace.Add(nameof(OnActionExecuting));

    public void OnActionExecuted(ActionExecutedContext context) => trace.Add(nameof(OnActionExecuted));

    public void OnException(ExceptionContext context) => trace.Add(nameof(OnException));

    public void OnResultExecuting(ResultExecutingContext context) => trace.Add(nameof(OnResultExecuting));

    public void OnResultExecuted(ResultExecutedContext context) => trace.Add(nameof(OnResultExecuted));
}

[TypeFilter<TraceFilter>]
public class TraceController(List<string> trace) : Controller
{
    public IActionResult Index()
    {
        trace.Add("Index action");
        return Content("Traced");
    }

    public IActionResult Fail()
    {
        trace.Add("Fail action");
        throw new InvalidOperationException("Failed on purpose");
    }

    [AuthorizeAction("Write")]
    public IActionResult Forbidden() => Content("Never reached");
}

// Takes the user from a header. An authorization filter runs before the resource filters.
public class TestUserAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.Request.Headers["Test-User"].ToString() is { Length: > 0 } name)
        {
            context.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], "Test"));
        }
    }
}

[TestUser]
[CacheResource]
public class CountedController : Controller
{
    private static int _calls;

    public IActionResult Index(string? page) => Content($"call {Interlocked.Increment(ref _calls)}, page {page}, user {User.Identity?.Name}");
}

public class ValidatedController : Controller
{
    [ValidateModel]
    [AddHeader]
    public IActionResult Two(int first, int second) => Content($"{first} and {second}");
}

public class ThrowAtAttribute(string stage) : Attribute, IAuthorizationFilter, IResourceFilter, IActionFilter, IResultFilter
{
    public void OnAuthorization(AuthorizationFilterContext context) => ThrowAt("authorization filter");

    public void OnResourceExecuting(ResourceExecutingContext context) => ThrowAt("resource filter");

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }

    public void OnActionExecuting(ActionExecutingContext context) => ThrowAt("action filter");

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }

    public void OnResultExecuting(ResultExecutingContext context) => ThrowAt("result filter");

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }

    private void ThrowAt(string current)
    {
        if (current == stage)
        {
            throw new InvalidOperationException($"Thrown in the {stage}");
        }
    }
}

public class ThrowingController : Controller
{
    public IActionResult Action() => throw new InvalidOperationException("Thrown in the action");

    [ThrowAt("action filter")]
    public IActionResult ActionFilter() => Content("Never reached");

    [ThrowAt("authorization filter")]
    public IActionResult AuthorizationFilter() => Content("Never reached");

    [ThrowAt("resource filter")]
    public IActionResult ResourceFilter() => Content("Never reached");

    [ThrowAt("result filter")]
    public IActionResult ResultFilter() => Content("Never reached");

    public IActionResult MissingView() => View("ThisViewDoesNotExist");
}

public class ThrowingConstructorController : Controller
{
    public ThrowingConstructorController() => throw new InvalidOperationException("Thrown in the constructor");

    public IActionResult Index() => Content("Never reached");
}
