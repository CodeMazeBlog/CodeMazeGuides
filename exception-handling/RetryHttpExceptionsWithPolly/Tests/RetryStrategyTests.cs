using System.Net;
using RetryHttpExceptionsWithPolly;

namespace Tests;

public class RetryStrategyTests
{
    [Fact]
    public async Task GivenServerThatRecovers_WhenRetryStrategyExecutes_ThenItStopsAfterTheFirstSuccess()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.TooManyRequests, HttpStatusCode.TooManyRequests, HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);

        await RetryStrategy.ExecuteAsync(httpClient);

        Assert.Equal(3, handler.Calls);
    }

    [Fact]
    public async Task GivenServerThatKeepsRateLimiting_WhenRetryStrategyExecutes_ThenItThrowsAfterThreeRetries()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.TooManyRequests);
        using var httpClient = new HttpClient(handler);

        await Assert.ThrowsAsync<RateLimitedException>(() => RetryStrategy.ExecuteAsync(httpClient));

        Assert.Equal(4, handler.Calls);
    }

    [Fact]
    public async Task GivenNotFoundResponse_WhenRetryStrategyExecutes_ThenItDoesNotRetry()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.NotFound);
        using var httpClient = new HttpClient(handler);

        await Assert.ThrowsAsync<HttpRequestException>(() => RetryStrategy.ExecuteAsync(httpClient));

        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task GivenHealthyServer_WhenCircuitBreakerStrategyExecutes_ThenItSendsOneRequest()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);

        await CircuitBreakerStrategy.ExecuteAsync(httpClient);

        Assert.Equal(1, handler.Calls);
    }
}
