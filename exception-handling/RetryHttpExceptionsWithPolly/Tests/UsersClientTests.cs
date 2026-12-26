using System.Net;
using Microsoft.Extensions.DependencyInjection;
using RetryHttpExceptionsWithPolly;

namespace Tests;

public class UsersClientTests
{
    [Fact]
    public async Task GivenServerThatRecovers_WhenGettingUsers_ThenTheClientRetries()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.TooManyRequests, HttpStatusCode.OK);
        await using var provider = CreateProvider(handler);
        var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("users");

        using var response = await client.GetAsync("/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, handler.Calls);
    }

    [Fact]
    public async Task GivenServerThatKeepsFailing_WhenGettingUsers_ThenTheLastResponseIsReturned()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.TooManyRequests);
        await using var provider = CreateProvider(handler);
        var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("users");

        using var response = await client.GetAsync("/users");

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal(4, handler.Calls);
    }

    [Fact]
    public async Task GivenPostRequest_WhenTheServerFails_ThenTheClientDoesNotRetry()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.InternalServerError);
        await using var provider = CreateProvider(handler);
        var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("users");

        using var response = await client.PostAsync("/users", new StringContent("{}"));

        Assert.Equal(1, handler.Calls);
    }

    private static ServiceProvider CreateProvider(HttpMessageHandler handler)
    {
        var services = new ServiceCollection();
        services.AddUsersClient().ConfigurePrimaryHttpMessageHandler(() => handler);

        return services.BuildServiceProvider();
    }
}
