using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StateManagement.Models;

namespace StateManagement.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        //read cookie from Request object
        string? userName = Request.Cookies["UserName"];
        return View("Index", userName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(IFormCollection form)
    {
        string userName = form["userName"].ToString();

        //set the key value in Cookie
        CookieOptions option = new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddMinutes(10),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax
        };
        Response.Cookies.Append("UserName", userName, option);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveCookie()
    {
        //Delete the cookie
        Response.Cookies.Delete("UserName");
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
