using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Test.Controllers;

public class ContactsControllerTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task WhenInvokingGet_ThenReturnsContactLink()
    {
        var content = await _client.GetStringAsync("/api/contact");

        Assert.Equal("visit us at https://code-maze.com/contact/", content);
    }
}
