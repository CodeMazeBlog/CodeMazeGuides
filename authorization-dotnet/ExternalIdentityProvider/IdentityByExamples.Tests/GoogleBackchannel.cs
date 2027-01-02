using System.Net;
using System.Net.Http.Json;

namespace IdentityByExamples.Tests;

// Answers the two requests that the Google handler sends from the server: the code exchange and the user information.
public class GoogleBackchannel : HttpMessageHandler
{
    public object? Account { get; set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        object? body = request.RequestUri!.AbsoluteUri switch
        {
            "https://oauth2.googleapis.com/token" => new { access_token = "fake-access", token_type = "Bearer", expires_in = 3599 },
            "https://www.googleapis.com/oauth2/v3/userinfo" => Account,
            _ => null
        };

        return Task.FromResult(body is null
            ? new HttpResponseMessage(HttpStatusCode.NotFound)
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(body, options: new()) });
    }
}
