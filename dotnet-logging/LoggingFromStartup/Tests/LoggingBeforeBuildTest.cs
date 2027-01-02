extern alias BeforeBuild;

using Microsoft.AspNetCore.Hosting;

namespace Tests;

public class LoggingBeforeBuildTest
{
    [Fact]
    public async Task WhenConnectionStringIsPresent_ThenApplicationStarts()
    {
        await using var factory = new WebApplicationFactory<BeforeBuild::Program>().WithWebHostBuilder(
            webBuilder => webBuilder.UseSetting("ConnectionStrings:Default", "Data Source=test"));
        using var client = factory.CreateClient();

        var response = await client.GetStringAsync("/");

        Assert.Equal("The application is running", response);
    }

    [Fact]
    public async Task WhenConnectionStringIsMissing_ThenNoHostIsBuilt()
    {
        var exitCode = Environment.ExitCode;

        try
        {
            await using var factory = new WebApplicationFactory<BeforeBuild::Program>();

            Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
        }
        finally
        {
            // Program.cs reports the failure through Environment.ExitCode, which the test process shares
            Environment.ExitCode = exitCode;
        }
    }
}
