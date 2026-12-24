using System.Data;
using System.Net.Http.Json;
using Microsoft.Data.SqlClient;
using NLog;

namespace Tests;

public class DatabaseTargetTests : IClassFixture<NlogApiFactory>
{
    private const string ControllerLogger = "Nlog.API.Controllers.WeatherForecastController";

    private readonly HttpClient _client;

    public DatabaseTargetTests(NlogApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<InsertedRow[]> CallEndpointAsync()
    {
        LogManager.Flush();
        RecordingDbConnection.Rows.Clear();

        var body = await _client.GetFromJsonAsync<string[]>("/weatherforecast?token=secret");
        LogManager.Flush();

        Assert.Equal(["Cool", "Weather"], body!);

        return [.. RecordingDbConnection.Rows];
    }

    private static object? Value(InsertedRow row, string parameter) => row.Parameters[parameter].Value;

    [Fact]
    public async Task WhenEndpointIsCalled_ThenEachLogCallBecomesOneRow()
    {
        var rows = await CallEndpointAsync();

        var own = rows.Where(row => Equals(Value(row, "@logger"), ControllerLogger)).ToArray();

        Assert.Equal(["Debug", "Info", "Warn", "Error"], own.Select(row => Value(row, "@level")));
        Assert.All(own, row => Assert.StartsWith("INSERT INTO Logs(", row.CommandText));
    }

    [Fact]
    public async Task WhenEndpointIsCalled_ThenDateIsSentAsTypedParameter()
    {
        var rows = await CallEndpointAsync();

        Assert.NotEmpty(rows);
        Assert.All(rows, row =>
        {
            Assert.Equal(SqlDbType.DateTime2, row.Parameters["@datetime"].SqlDbType);
            Assert.IsType<DateTime>(Value(row, "@datetime"));
        });
    }

    [Fact]
    public async Task WhenExceptionIsLogged_ThenItFillsExceptionAndStackTraceColumns()
    {
        var rows = await CallEndpointAsync();

        var error = Assert.Single(rows, row => Equals(Value(row, "@level"), "Error"));
        var stackTrace = Assert.IsType<string>(Value(error, "@trace"));

        Assert.Equal("System.InvalidOperationException The weather station is offline", Value(error, "@exception"));
        Assert.Contains("WeatherForecastController.Get()", stackTrace);
    }

    [Fact]
    public async Task WhenUrlHasQueryString_ThenOnlyThePathIsStored()
    {
        var rows = await CallEndpointAsync();

        var own = rows.Where(row => Equals(Value(row, "@logger"), ControllerLogger)).ToArray();

        Assert.NotEmpty(own);
        Assert.All(own, row => Assert.Equal("http://localhost/weatherforecast", Value(row, "@url")));
    }

    [Fact]
    public async Task WhenConnectionIsOpened_ThenConnectionStringComesFromAppSettings()
    {
        await CallEndpointAsync();

        var connectionString = new SqlConnectionStringBuilder(RecordingDbConnection.ConnectionStrings.Last());

        Assert.Equal("Nlog", connectionString.InitialCatalog);
        Assert.True(connectionString.TrustServerCertificate);
    }

    [Theory]
    [InlineData("Microsoft.AspNetCore.Routing.EndpointMiddleware", false, true)]
    [InlineData("Microsoft.Hosting.Lifetime", true, true)]
    [InlineData(ControllerLogger, true, true)]
    public void WhenRulesAreApplied_ThenMicrosoftInfoMessagesAreSkipped(string name, bool info, bool warn)
    {
        var logger = LogManager.GetLogger(name);

        Assert.Equal(info, logger.IsInfoEnabled);
        Assert.Equal(warn, logger.IsWarnEnabled);
    }
}
