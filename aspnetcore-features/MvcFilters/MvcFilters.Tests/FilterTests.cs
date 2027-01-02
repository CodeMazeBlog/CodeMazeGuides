using System.Net;

namespace MvcFilters.Tests;

public class FilterTests
{
    [Theory]
    [InlineData("/", HttpStatusCode.OK)]
    [InlineData("/Home/Read", HttpStatusCode.OK)]
    [InlineData("/Home/Edit", HttpStatusCode.Forbidden)]
    public async Task AuthorizationFilter_LetsOnlyTheReadPermissionThrough(string address, HttpStatusCode expected)
    {
        using var app = new TestApp();

        var response = await app.CreateBrowser().GetAsync(address);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task CachedPage_ReturnsTheFirstContentAgain()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        var first = await browser.GetStringAsync("/Cached");

        Assert.StartsWith("This content was generated at ", first);
        Assert.Equal(first, await browser.GetStringAsync("/Cached"));
    }

    [Fact]
    public async Task CacheFilter_RunsTheActionOnlyOnce_ForTheSameAddress()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        var first = await browser.GetStringAsync("/Counted/Index/same-address");

        Assert.Equal(first, await browser.GetStringAsync("/Counted/Index/same-address"));
    }

    [Fact]
    public async Task CacheFilter_KeepsDifferentQueryStringsApart()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        Assert.Contains("page 1", await browser.GetStringAsync("/Counted/Index/query?page=1"));
        Assert.Contains("page 2", await browser.GetStringAsync("/Counted/Index/query?page=2"));
    }

    [Fact]
    public async Task CacheFilter_DoesNotShowTheContentOfALoggedInUserToAnotherVisitor()
    {
        using var app = new TestApp();
        var anna = app.CreateBrowser();
        anna.DefaultRequestHeaders.Add("Test-User", "Anna");

        Assert.Contains("user Anna", await anna.GetStringAsync("/Counted/Index/users"));
        Assert.DoesNotContain("Anna", await app.CreateBrowser().GetStringAsync("/Counted/Index/users"));
    }

    [Fact]
    public async Task ValidateModel_AcceptsAValidBook()
    {
        using var app = new TestApp();

        var response = await TestApp.SubmitBookAsync(app.CreateBrowser(), "The Hobbit");

        Assert.Equal("Received: The Hobbit", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task ValidateModel_RefusesABookWithoutAName(string? name)
    {
        using var app = new TestApp();

        var response = await TestApp.SubmitBookAsync(app.CreateBrowser(), name);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("{\"Name\":[\"The Name field is required.\"]}", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ValidateModel_WorksOnAnActionWithTwoParameters()
    {
        using var app = new TestApp();

        var html = await app.CreateBrowser().GetStringAsync("/Validated/Two?first=1&second=2");

        Assert.Equal("1 and 2", html);
    }

    [Fact]
    public async Task CreateBook_WithoutTheAntiforgeryToken_IsRefused()
    {
        using var app = new TestApp();

        var response = await app.CreateBrowser().PostAsync("/Books/Create", new FormUrlEncodedContent([new("Name", "The Hobbit")]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ExceptionFilter_ShowsTheMessageInDevelopment()
    {
        using var app = new TestApp();

        var response = await app.CreateBrowser().GetAsync("/Home/GenerateError");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("<h1>An Error has Occurred</h1>", html);
        Assert.Contains("The method or operation is not implemented.", html);
    }

    [Fact]
    public async Task ExceptionFilter_HidesTheMessageFromVisitors_AndLogsTheException()
    {
        using var app = new TestApp("Production");

        var response = await app.CreateBrowser().GetAsync("/Home/GenerateError");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("Please try again later.", html);
        Assert.DoesNotContain("not implemented", html);
        Assert.IsType<NotImplementedException>(Assert.Single(app.Errors.Exceptions));
    }

    [Theory]
    [InlineData("/Throwing/Action")]
    [InlineData("/Throwing/ActionFilter")]
    [InlineData("/ThrowingConstructor")]
    public async Task ExceptionFilter_HandlesExceptionsAroundTheAction(string address)
    {
        using var app = new TestApp("Production");

        var html = await (await app.CreateBrowser().GetAsync(address)).Content.ReadAsStringAsync();

        Assert.Contains("<h1>An Error has Occurred</h1>", html);
    }

    // The page of UseExceptionHandler("/Home/Error") shows that the exception went past the filter.
    [Theory]
    [InlineData("/Throwing/AuthorizationFilter")]
    [InlineData("/Throwing/ResourceFilter")]
    [InlineData("/Throwing/ResultFilter")]
    [InlineData("/Throwing/MissingView")]
    public async Task ExceptionFilter_MissesExceptionsOutsideTheAction(string address)
    {
        using var app = new TestApp("Production");

        var html = await (await app.CreateBrowser().GetAsync(address)).Content.ReadAsStringAsync();

        Assert.DoesNotContain("<h1>An Error has Occurred</h1>", html);
        Assert.Contains("An error occurred while processing your request.", html);
    }

    [Fact]
    public async Task ResultFilter_AddsTheHeader_OnlyToTheMarkedAction()
    {
        using var app = new TestApp();
        var browser = app.CreateBrowser();

        var marked = await browser.GetAsync("/Home/TestResultFilter");
        var other = await browser.GetAsync("/Home/Index");

        Assert.Equal("This header was added by result filter.", Assert.Single(marked.Headers.GetValues("OnResultExecuting")));
        Assert.False(other.Headers.Contains("OnResultExecuting"));
    }
}
