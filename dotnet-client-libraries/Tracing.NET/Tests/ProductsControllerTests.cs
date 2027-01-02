using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Tracing.NET.Controllers;
using Tracing.NET.Data;

namespace Tests;

public class ProductsControllerTests
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        var options = new DbContextOptionsBuilder<ProductsDataContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var dataContext = new ProductsDataContext(options);
        dataContext.Database.EnsureCreated();
        _controller = new ProductsController(dataContext);
    }

    [Fact]
    public async Task GivenInitialRequest_WhenGetProductsCalled_ChecksCacheForProducts()
    {
        var activities = new List<Activity>();
        using var listener = SetupActivityListener(activities);

        var result = await _controller.GetProducts();

        Assert.Equal(2, result.Count());
        var activity = Assert.Single(activities);
        Assert.Equal("CheckCache", activity.DisplayName);
    }

    [Fact]
    public async Task GivenSecondRequest_WhenGetProductsCalled_ReturnsProductsFromCache()
    {
        await _controller.GetProducts();
        var activities = new List<Activity>();
        using var listener = SetupActivityListener(activities);

        await _controller.GetProducts();

        var activity = Assert.Single(activities);
        var activityEvent = Assert.Single(activity.Events);
        Assert.Equal("ProductsRetrievedFromCache", activityEvent.Name);
        Assert.Contains(new KeyValuePair<string, object?>("products.count", 2), activityEvent.Tags);
    }

    [Fact]
    public async Task GivenBaggageOnParent_WhenGetProductsCalled_CopiesUserIdToTag()
    {
        var activities = new List<Activity>();
        using var listener = SetupActivityListener(activities);
        using var parent = new Activity("Request").SetBaggage("UserId", "1234").Start();

        await _controller.GetProducts();

        var activity = Assert.Single(activities);
        Assert.Equal("1234", activity.GetTagItem("UserId"));
        Assert.Equal(parent.TraceId, activity.TraceId);
    }

    [Fact]
    public async Task GivenNoListener_WhenGetProductsCalled_StillReturnsProducts()
    {
        var result = await _controller.GetProducts();

        Assert.Equal(2, result.Count());
    }

    private static ActivityListener SetupActivityListener(List<Activity> activities)
    {
        var activityListener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == "Tracing.NET",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStarted = activities.Add
        };
        ActivitySource.AddActivityListener(activityListener);
        return activityListener;
    }
}
