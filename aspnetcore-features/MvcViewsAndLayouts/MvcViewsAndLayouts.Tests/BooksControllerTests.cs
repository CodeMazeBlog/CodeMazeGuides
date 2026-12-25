using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace MvcViewsAndLayouts.Tests;

public sealed class BooksControllerTests : IDisposable
{
    private readonly BookStoreFactory _factory = new();
    private readonly BookStoreClient _client;

    public BooksControllerTests()
    {
        _factory.CreateDatabase();
        _client = new BookStoreClient(_factory);
    }

    private static Dictionary<string, string> EmptyForm() => new()
    {
        ["Id"] = "1",
        ["Title"] = "",
        ["Genre"] = "",
        ["Price"] = "",
        ["PublishDate"] = ""
    };

    [Fact]
    public async Task WhenIndexIsRequested_ThenTheHeadersAreTheNamesOfTheProperties()
    {
        var page = await _client.GetPageAsync("/Books");

        Assert.Contains(">Id</label>", page);
        Assert.Contains(">Book Title</label>", page);
        Assert.Contains(">Genre</label>", page);
        Assert.Contains(">Price</label>", page);
        Assert.Contains(">Publish Date</label>", page);
        Assert.Contains("Book1", page);
        Assert.Contains("$20.00", page);
        Assert.Contains("4/23/2012", page);
        Assert.DoesNotContain("12:00:00 AM", page);
    }

    [Fact]
    public async Task WhenThereAreNoBooks_ThenIndexStillHasItsHeaders()
    {
        _factory.Execute(context => context.Book.ExecuteDelete());

        var page = await _client.GetPageAsync("/Books");

        Assert.Contains(">Book Title</label>", page);
        Assert.DoesNotContain("Book1", page);
    }

    [Theory]
    [InlineData("/Books")]
    [InlineData("/Books/Details/1")]
    [InlineData("/Books/Edit/1")]
    public async Task WhenAPageIsRequested_ThenEveryLinkOfThePageHasAnAnswer(string url)
    {
        var page = await _client.GetPageAsync(url);
        var links = Regex.Matches(page, "<a[^>]* href=\"(?<url>[^\"]*)\"").Select(link => link.Groups["url"].Value).Distinct();

        foreach (var link in links)
        {
            var response = await _client.GetAsync(link);

            Assert.True(response.IsSuccessStatusCode, $"{link} gives {(int)response.StatusCode}");
        }
    }

    [Fact]
    public async Task WhenDetailsIsRequested_ThenThePartialViewIsPartOfThePage()
    {
        var page = await _client.GetPageAsync("/Books/Details/1");

        Assert.Contains("Book1", page);
        Assert.Contains("$20.00", page);
        Assert.Contains("4/23/2012", page);
        Assert.Contains("<h3>Authors</h3>", page);
        Assert.Contains("This section is used to display information about authors.", page);
    }

    [Fact]
    public async Task WhenAPageIsRequested_ThenTheLayoutIsAroundTheView()
    {
        var page = await _client.GetPageAsync("/Books/Details/1");

        Assert.Contains("<title>Details - BookStoreWithData</title>", page);
        Assert.Contains("class=\"navbar ", page);
        Assert.Contains("class=\"border-top footer text-muted\"", page);
        Assert.Contains("<script src=\"/js/site.js", page);
    }

    [Theory]
    [InlineData("Genre1")]
    [InlineData("")]
    public async Task WhenTheEditFormIsFilledCorrectly_ThenTheBookIsUpdated(string genre)
    {
        var response = await _client.PostFormAsync("/Books/Edit/1", new()
        {
            ["Id"] = "1",
            ["Title"] = "Changed",
            ["Genre"] = genre,
            ["Price"] = "25",
            ["PublishDate"] = "2012-04-23"
        });

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Books", response.Headers.Location?.ToString());
        Assert.Equal("Changed", _factory.Execute(context => context.Book.Find(1))!.Title);
    }

    [Fact]
    public async Task WhenTheEditFormIsEmpty_ThenOnlyTheFieldsHaveMessages()
    {
        var response = await _client.PostFormAsync("/Books/Edit/1", EmptyForm());
        var page = await BookStoreClient.ReadPageAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("The Book Title field is required.", BookStoreClient.ErrorFor(page, "Title"));
        Assert.Null(BookStoreClient.ErrorFor(page, "Genre"));
        Assert.Equal("The value '' is invalid.", BookStoreClient.ErrorFor(page, "Price"));
        Assert.Equal("The value '' is invalid.", BookStoreClient.ErrorFor(page, "PublishDate"));
        Assert.DoesNotContain("validation-summary-errors", page);
    }

    [Fact]
    public async Task WhenTheAntiforgeryFieldIsMissing_ThenTheEditIsRefused()
    {
        var response = await _client.PostWithoutFieldAsync("/Books/Edit/1", EmptyForm());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
