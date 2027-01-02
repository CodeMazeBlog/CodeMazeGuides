using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MvcStateManagement.Tests;

public class StateManagementTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string FirstTimeText = "Hey, seems like it's your first time here! Please provide your name:";

    private readonly PageClient _client = new(factory);

    // Cookies

    [Fact]
    public async Task WhenThereIsNoCookie_ThenThePageAsksForTheName()
    {
        Assert.Equal(FirstTimeText, await _client.GetTextAsync("/"));
    }

    [Fact]
    public async Task WhenTheNameIsPosted_ThenTheCookieIsSetAndThePageGreetsTheUser()
    {
        var response = await PostNameAsync("John");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.Headers.Location?.OriginalString);

        var cookie = UserNameCookie(response);
        Assert.StartsWith("UserName=John; expires=", cookie);
        Assert.EndsWith("; path=/; secure; samesite=lax; httponly", cookie);

        Assert.Equal("Welcome back, John", await _client.GetTextAsync("/"));
    }

    [Fact]
    public async Task WhenTheNameContainsMarkup_ThenThePageShowsItAsText()
    {
        await PostNameAsync("<b>Žana; Ana</b>");

        Assert.Equal("Welcome back, <b>Žana; Ana</b>", await _client.GetTextAsync("/"));
    }

    [Fact]
    public async Task WhenForgetMeIsPosted_ThenTheCookieIsRemovedAndThePageAsksForTheName()
    {
        await PostNameAsync("John");

        var response = await _client.PostFormAsync("/", "/Home/RemoveCookie", []);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("UserName=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/", UserNameCookie(response));
        Assert.Equal(FirstTimeText, await _client.GetTextAsync("/"));
    }

    [Fact]
    public async Task WhenRemoveCookieIsRequestedWithGet_ThenTheCookieStays()
    {
        await PostNameAsync("John");

        var response = await _client.GetAsync("/Home/RemoveCookie");

        Assert.False(response.IsSuccessStatusCode);
        Assert.Equal("Welcome back, John", await _client.GetTextAsync("/"));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Home/RemoveCookie")]
    [InlineData("/Welcome/SetHiddenFieldValue")]
    public async Task WhenAFormIsPostedWithoutTheAntiforgeryField_ThenItIsRefused(string url)
    {
        var response = await _client.PostAsync(url, new() { ["userName"] = "John", ["Id"] = "101" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Session state

    [Fact]
    public async Task WhenTheSessionHoldsValues_ThenThePageShowsThem()
    {
        var response = await _client.GetAsync("/welcome");

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith(".AspNetCore.Session=", cookie);
        Assert.EndsWith("; path=/; samesite=lax; httponly", cookie);

        Assert.Equal("Get Name John Age 32", await _client.GetTextAsync("/welcome/get"));
    }

    [Fact]
    public async Task WhenTheSessionIsEmpty_ThenThePageShowsNoValues()
    {
        Assert.Equal("Get Name Age", await _client.GetTextAsync("/welcome/get"));
    }

    [Fact]
    public async Task WhenAnotherBrowserAsks_ThenItDoesNotSeeTheSession()
    {
        await _client.GetAsync("/welcome");

        Assert.Equal("Get Name Age", await new PageClient(factory).GetTextAsync("/welcome/get"));
    }

    // Query strings

    [Theory]
    [InlineData("/welcome/getquerystring?name=John&age=31", "GetQueryString Name John Age 31")]
    [InlineData("/welcome/getquerystring", "GetQueryString Name Age")]
    public async Task WhenTheQueryStringHoldsValues_ThenThePageShowsThem(string url, string expected)
    {
        Assert.Equal(expected, await _client.GetTextAsync(url));
    }

    // Hidden fields

    [Fact]
    public async Task WhenTheFormIsShown_ThenItHoldsTheIdInAHiddenField()
    {
        var page = await (await _client.GetAsync("/Welcome/SetHiddenFieldValue")).Content.ReadAsStringAsync();

        Assert.Contains("id=\"Id\" name=\"Id\" type=\"hidden\" value=\"101\"", page);
    }

    [Theory]
    [InlineData("101", HttpStatusCode.OK, "User Id : 101")]
    [InlineData("999", HttpStatusCode.BadRequest, "The user id is not valid.")]
    [InlineData("", HttpStatusCode.BadRequest, "The user id is not valid.")]
    public async Task WhenTheHiddenFieldIsPosted_ThenTheServerChecksIt(string id, HttpStatusCode status, string text)
    {
        const string url = "/Welcome/SetHiddenFieldValue";

        var response = await _client.PostFormAsync(url, url, new() { ["Id"] = id });

        Assert.Equal(status, response.StatusCode);
        Assert.Equal(text, await response.Content.ReadAsStringAsync());
    }

    // TempData

    [Fact]
    public async Task WhenTempDataIsKept_ThenTheThirdPageStillShowsIt()
    {
        await _client.GetAsync("/tempdata/first");

        Assert.Equal("Second User Id : 101", await _client.GetTextAsync("/tempdata/second"));
        Assert.Equal("Third User Id : 101", await _client.GetTextAsync("/tempdata/third"));
    }

    [Fact]
    public async Task WhenTempDataIsReadWithoutKeep_ThenTheNextRequestDoesNotHaveIt()
    {
        await _client.GetAsync("/tempdata/first");

        Assert.Equal("Third User Id : 101", await _client.GetTextAsync("/tempdata/third"));
        Assert.Equal("Third User Id :", await _client.GetTextAsync("/tempdata/third"));
    }

    // Passing data into views

    [Theory]
    [InlineData("/viewdata", "ViewData User Id : 101")]
    [InlineData("/viewbag", "ViewBag User Id : 101 Name : John Age : 31")]
    public async Task WhenTheActionSetsViewDataOrViewBag_ThenTheViewShowsTheValues(string url, string expected)
    {
        Assert.Equal(expected, await _client.GetTextAsync(url));
    }

    private Task<HttpResponseMessage> PostNameAsync(string name) =>
        _client.PostFormAsync("/", "/", new() { ["userName"] = name });

    private static string UserNameCookie(HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("UserName="));
}
