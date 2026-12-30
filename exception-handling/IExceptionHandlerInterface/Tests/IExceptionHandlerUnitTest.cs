using IExceptionHandlerInterface.Middleware;
using IExceptionHandlerInterface.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Http.Json;

namespace Tests;

public class IExceptionHandlerUnitTest(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task WhenGetByIdEndpointIsCalled_ThenReturnBookIfExists()
    {
        var response = await _client.GetAsync("/books/1");
        var book = await response.Content.ReadFromJsonAsync<Book>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("The Catcher in the Rye", book?.Title);
    }

    [Fact]
    public async Task WhenGetByIdIsCalled_ThenReturnBadRequestForNonexistentBook()
    {
        var response = await _client.GetAsync("/books/100");
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(400, error?.StatusCode);
        Assert.Equal("Book with Id 100 not found.", error?.Message);
    }

    [Fact]
    public async Task WhenGetAllBooksEndpointIsCalled_ThenReturnAllBooks()
    {
        var response = await _client.GetAsync("/books");
        var books = await response.Content.ReadFromJsonAsync<List<Book>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, books?.Count);
    }

    [Fact]
    public async Task WhenEndpointThrowsNotImplementedException_ThenReturnInternalServerErrorWithoutDetails()
    {
        var response = await _client.GetAsync("/books/get-by-author");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("not implemented", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task WhenExceptionIsNotBadHttpRequestException_ThenBadRequestHandlerReturnsFalse()
    {
        var handler = new BadRequestExceptionHandler(NullLogger<BadRequestExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(
            new DefaultHttpContext(), new NotImplementedException(), CancellationToken.None);

        Assert.False(handled);
    }

    [Fact]
    public async Task WhenExceptionIsBadHttpRequestException_ThenBadRequestHandlerUsesItsStatusCode()
    {
        var handler = new BadRequestExceptionHandler(NullLogger<BadRequestExceptionHandler>.Instance);
        var context = new DefaultHttpContext();

        var handled = await handler.TryHandleAsync(
            context,
            new BadHttpRequestException("Request body too large.", StatusCodes.Status413PayloadTooLarge),
            CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status413PayloadTooLarge, context.Response.StatusCode);
    }
}
