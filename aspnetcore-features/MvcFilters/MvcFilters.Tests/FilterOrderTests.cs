using System.Net;

namespace MvcFilters.Tests;

public class FilterOrderTests
{
    [Fact]
    public async Task EveryFilterStage_RunsInThisOrder()
    {
        using var app = new TestApp();

        await app.CreateBrowser().GetStringAsync("/Trace");

        Assert.Equal(
        [
            "OnAuthorization",
            "OnResourceExecuting",
            "OnActionExecuting",
            "Index action",
            "OnActionExecuted",
            "OnResultExecuting",
            "OnResultExecuted",
            "OnResourceExecuted"
        ], app.Trace);
    }

    [Fact]
    public async Task ExceptionInTheAction_SkipsTheResultFilters()
    {
        using var app = new TestApp();

        await app.CreateBrowser().GetAsync("/Trace/Fail");

        Assert.Equal(
        [
            "OnAuthorization",
            "OnResourceExecuting",
            "OnActionExecuting",
            "Fail action",
            "OnActionExecuted",
            "OnException",
            "OnResourceExecuted"
        ], app.Trace);
    }

    [Fact]
    public async Task RefusedRequest_StopsAfterTheAuthorizationFilters()
    {
        using var app = new TestApp();

        var response = await app.CreateBrowser().GetAsync("/Trace/Forbidden");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(["OnAuthorization"], app.Trace);
    }
}
