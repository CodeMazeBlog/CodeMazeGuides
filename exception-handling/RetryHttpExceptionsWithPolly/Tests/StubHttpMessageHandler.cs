using System.Net;
using System.Net.Http.Headers;

namespace Tests;

public class StubHttpMessageHandler(params HttpStatusCode[] statusCodes) : HttpMessageHandler
{
    public int Calls { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var statusCode = statusCodes[Math.Min(Calls, statusCodes.Length - 1)];
        Calls++;

        var response = new HttpResponseMessage(statusCode) { RequestMessage = request };
        response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);

        return Task.FromResult(response);
    }
}
