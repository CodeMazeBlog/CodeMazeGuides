using System.Net;
using BookStoreWithData.Data;
using Microsoft.EntityFrameworkCore;

namespace MvcWorkingWithData.Tests;

public sealed class BooksControllerTests : IDisposable
{
    private readonly BookStoreFactory _factory = new();
    private readonly BookStoreClient _client;

    public BooksControllerTests()
    {
        _factory.CreateDatabase();
        _client = new BookStoreClient(_factory);
    }

    private static Dictionary<string, string> FilledForm() => new()
    {
        ["Title"] = "Book3",
        ["Genre"] = "Genre3",
        ["Price"] = "40",
        ["PublishDate"] = "2020-05-16"
    };

    [Fact]
    public async Task WhenTheListingPageIsRequested_ThenTheSeededBooksAreDisplayed()
    {
        var page = await _client.GetPageAsync("/Books");

        Assert.Contains("Book1", page);
        Assert.Contains("$20.00", page);
        Assert.Contains("4/23/2012", page);
        Assert.Contains("Book2", page);
        Assert.Contains("$30.00", page);
        Assert.Contains("6/13/2008", page);
        Assert.Contains("href=\"/Books/Create\"", page);
        Assert.Contains("href=\"/Books/Edit/1\"", page);
        Assert.Contains("href=\"/Books/Details/1\"", page);
        Assert.Contains("href=\"/Books/Delete/1\"", page);
    }

    [Theory]
    [InlineData("/Books/Details/1", HttpStatusCode.OK)]
    [InlineData("/Books/Details", HttpStatusCode.NotFound)]
    [InlineData("/Books/Details/99", HttpStatusCode.NotFound)]
    [InlineData("/Books/Edit/99", HttpStatusCode.NotFound)]
    [InlineData("/Books/Delete/99", HttpStatusCode.NotFound)]
    public async Task WhenABookIsRequested_ThenOnlyAnExistingIdHasAPage(string url, HttpStatusCode expected)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("Genre3")]
    [InlineData("")]
    public async Task WhenTheCreateFormIsPosted_ThenTheBookIsSaved(string genre)
    {
        var form = FilledForm();
        form["Genre"] = genre;

        var response = await _client.PostFormAsync("/Books/Create", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Books", response.Headers.Location?.ToString());

        var book = _factory.Execute(context => context.Book.Single(b => b.Title == "Book3"));

        Assert.Equal(3, book.Id);
        Assert.Equal(genre.Length == 0 ? null : genre, book.Genre);
        Assert.Equal(40, book.Price);
        Assert.Equal(new DateTime(2020, 5, 16), book.PublishDate);
    }

    [Fact]
    public async Task WhenTheCreateFormIsEmpty_ThenNothingIsSaved()
    {
        var response = await _client.PostFormAsync("/Books/Create", new()
        {
            ["Title"] = "",
            ["Genre"] = "",
            ["Price"] = "",
            ["PublishDate"] = ""
        });

        var page = await BookStoreClient.ReadPageAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("The Book Title field is required.", BookStoreClient.ErrorFor(page, "Title"));
        Assert.Null(BookStoreClient.ErrorFor(page, "Genre"));
        Assert.Equal(2, _factory.Execute(context => context.Book.Count()));
    }

    [Fact]
    public async Task WhenTheEditFormIsPosted_ThenTheBookIsUpdated()
    {
        var form = FilledForm();
        form["Id"] = "1";

        var response = await _client.PostFormAsync("/Books/Edit/1", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("Book3", _factory.Execute(context => context.Book.Find(1))!.Title);
        Assert.Equal(2, _factory.Execute(context => context.Book.Count()));
    }

    [Fact]
    public async Task WhenTheDeletePageIsOpened_ThenTheBookIsDeletedOnlyAfterTheConfirmation()
    {
        var page = await _client.GetPageAsync("/Books/Delete/1");

        Assert.Contains("Are you sure you want to delete this?", page);
        Assert.Equal(2, _factory.Execute(context => context.Book.Count()));

        var response = await _client.PostFormAsync("/Books/Delete/1", new() { ["Id"] = "1" });

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("Book2", _factory.Execute(context => context.Book.Single()).Title);
    }

    [Theory]
    [InlineData("/Books/Create")]
    [InlineData("/Books/Edit/1")]
    [InlineData("/Books/Delete/1")]
    public async Task WhenTheAntiforgeryFieldIsMissing_ThenThePostIsRefused(string url)
    {
        var response = await _client.PostWithoutFieldAsync(url, FilledForm());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(2, _factory.Execute(context => context.Book.Count()));
    }

    [Fact]
    public void WhenTheModelIsComparedWithTheMigrations_ThenNothingIsMissing()
    {
        // The comparison works on the model, it doesn't open a connection.
        var options = new DbContextOptionsBuilder<BookStoreWithDataContext>().UseSqlServer().Options;
        using var context = new BookStoreWithDataContext(options);

        Assert.False(context.Database.HasPendingModelChanges());
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
