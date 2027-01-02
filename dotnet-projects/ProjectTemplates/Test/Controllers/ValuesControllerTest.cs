using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Test.Controllers;

public class ValuesControllerTest(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task WhenInvokingGet_ThenReturnsGreeting()
    {
        var content = await _client.GetStringAsync("/api/values");

        Assert.Equal("Hi from {DOMAIN} Web API Template", content);
    }
}
