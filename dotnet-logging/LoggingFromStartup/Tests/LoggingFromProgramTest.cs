extern alias FromProgram;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace Tests;

public class LoggingFromProgramTest
{
    [Fact]
    public async Task WhenApplicationStarts_ThenAppLoggerWritesUnderTheApplicationName()
    {
        using var provider = new RecordingLoggerProvider();
        await using var factory = CreateFactory(provider);

        using var client = factory.CreateClient();

        Assert.Contains(("LoggingFromProgram", "This is an informational log from Program.cs"), provider.Entries);
    }

    [Fact]
    public async Task WhenGettingTestLog_ThenEndpointWritesUnderTheProgramCategory()
    {
        using var provider = new RecordingLoggerProvider();
        await using var factory = CreateFactory(provider);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("TestLog");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(("Program", "Testing logging from Minimal API endpoint in Program.cs"), provider.Entries);
    }

    private static WebApplicationFactory<FromProgram::Program> CreateFactory(RecordingLoggerProvider provider)
        => new WebApplicationFactory<FromProgram::Program>().WithWebHostBuilder(webBuilder =>
            webBuilder.ConfigureLogging(logging => logging.AddProvider(provider)));
}
