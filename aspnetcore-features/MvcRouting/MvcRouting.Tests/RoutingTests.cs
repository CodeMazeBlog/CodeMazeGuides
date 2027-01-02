using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MvcRouting.Tests;

public class RoutingTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly PageClient _client = new(factory);

    [Theory]
    [InlineData("/")]
    [InlineData("/Home")]
    [InlineData("/Home/Index")]
    [InlineData("/home/index")]
    public async Task WhenAnActionHasSeveralRoutes_ThenEachOneReachesIt(string url)
    {
        Assert.Equal("Books Index", await _client.GetTextAsync(url));
    }

    [Fact]
    public async Task WhenTheIdIsANumber_ThenDetailsGetsIt()
    {
        Assert.Equal("Details Book Id : 5", await _client.GetTextAsync("/Home/Details/5"));
    }

    [Theory]
    [InlineData("/Home/Details/abc")]
    [InlineData("/Home/Details")]
    [InlineData("/Books/Details/5")]
    [InlineData("/Books/Index")]
    public async Task WhenNoRouteMatches_ThenTheAnswerIsNotFound(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task WhenBooksIsRequestedWithGet_ThenListBooksAnswers()
    {
        Assert.Equal("Books Title", await _client.GetTextAsync("/books"));
    }

    [Fact]
    public async Task WhenBooksIsRequestedWithPost_ThenCreateBookAnswers()
    {
        var response = await _client.PostFormAsync("/books", "/books", new() { ["title"] = "Emma" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Created : Emma", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task WhenBooksIsPostedWithoutTheAntiforgeryField_ThenItIsRefused()
    {
        var response = await _client.PostAsync("/books", new() { ["title"] = "Emma" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("/blog", "Article :")]
    [InlineData("/blog/routing-in-mvc", "Article : routing-in-mvc")]
    [InlineData("/blog/2026/routing", "Article : 2026/routing")]
    public async Task WhenTheRouteIsACatchAll_ThenItTakesTheRestOfThePath(string url, string expected)
    {
        Assert.Equal(expected + " Read the article about routing", await _client.GetTextAsync(url));
    }

    [Fact]
    public async Task WhenALinkNamesARoute_ThenTheAddressComesFromIt()
    {
        var page = await (await _client.GetAsync("/blog")).Content.ReadAsStringAsync();

        Assert.Contains("<a href=\"/blog/routing-in-mvc\">", page);
    }

    [Fact]
    public async Task WhenOnlyAttributeRoutesAreMapped_ThenTheLinksOfTheLayoutStillWork()
    {
        var page = await (await _client.GetAsync("/")).Content.ReadAsStringAsync();

        Assert.DoesNotContain("href=\"\"", page);
        Assert.StartsWith("Privacy Policy", await _client.GetTextAsync("/Home/Privacy"));
        Assert.StartsWith("Error.", await _client.GetTextAsync("/Home/Error"));
    }
}
