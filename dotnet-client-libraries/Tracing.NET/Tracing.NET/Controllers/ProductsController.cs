using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Tracing.NET.Data;

namespace Tracing.NET.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private static readonly ActivitySource _activitySource = new("Tracing.NET");
    private static List<Product>? _products;

    private readonly ProductsDataContext _dataContext;

    public ProductsController(ProductsDataContext dataContext)
    {
        _dataContext = dataContext;
    }

    [HttpGet]
    public async Task<IEnumerable<Product>> GetProducts()
    {
        if (CheckCache(out var products))
        {
            return products;
        }

        _products = await _dataContext.Products.ToListAsync();
        return _products;
    }

    private static bool CheckCache(out IEnumerable<Product> products)
    {
        using var activity = _activitySource.StartActivity("CheckCache");

        var userId = activity?.GetBaggageItem("UserId");
        activity?.SetTag("UserId", userId);

        if (_products is not null)
        {
            var activityEvent = new ActivityEvent("ProductsRetrievedFromCache",
                tags: new ActivityTagsCollection { new("products.count", _products.Count) });
            activity?.AddEvent(activityEvent);
            products = _products;
            return true;
        }

        products = new List<Product>();
        return false;
    }
}
