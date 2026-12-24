using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace Tests;

public class LoggingFromStartupTest
{
    [Fact]
    public async Task WhenGettingWeatherForecast_ThenReturnSuccess()
    {
        await using var factory = new WebApplicationFactory<LoggingFromStartup.Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("WeatherForecast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WhenApplicationStarts_ThenConfigureWritesUnderTheStartupCategory()
    {
        using var provider = new RecordingLoggerProvider();
        await using var factory = new WebApplicationFactory<LoggingFromStartup.Program>().WithWebHostBuilder(
            webBuilder => webBuilder.ConfigureLogging(logging => logging.AddProvider(provider)));

        using var client = factory.CreateClient();

        Assert.Contains(("LoggingFromStartup.Startup", "This is an informational log from Startup.cs"), provider.Entries);
    }
}
