using System.Net;
using Exceptionless;
using Exceptionless.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

public class ExceptionlessCaptureTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ExceptionlessCaptureTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Exceptionless:ApiKey", "LOCAL_TEST_KEY_NOT_REAL");
            builder.UseSetting("Exceptionless:ServerUrl", "http://localhost:9");
        });
    }

    [Fact]
    public async Task GivenGetEndpoint_WhenItThrows_ThenExceptionlessCapturesAnErrorEvent()
    {
        var captured = new List<Event>();
        EventHandler<EventSubmittingEventArgs> handler = (_, e) =>
        {
            captured.Add(e.Event);
            e.Cancel = true;
        };

        ExceptionlessClient.Default.SubmittingEvent += handler;
        try
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/values");

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Contains(captured, e => e.Type == Event.KnownTypes.Error);
        }
        finally
        {
            ExceptionlessClient.Default.SubmittingEvent -= handler;
        }
    }
}
