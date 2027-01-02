using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcFilters.Filters;
using MvcFilters.Models;

namespace MvcFilters.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [AuthorizeAction("Read")]
    public IActionResult Read()
    {
        return View();
    }

    [AuthorizeAction("Write")]
    public IActionResult Edit()
    {
        return View();
    }

    public IActionResult GenerateError()
    {
        throw new NotImplementedException();
    }

    [AddHeader]
    public IActionResult TestResultFilter()
    {
        return View();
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
