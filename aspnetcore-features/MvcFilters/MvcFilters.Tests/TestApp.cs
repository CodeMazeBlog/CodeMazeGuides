using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MvcFilters.Tests;

public partial class TestApp(string environment = "Development") : WebApplicationFactory<Program>
{
    // The filter methods that ran, in order.
    public List<string> Trace { get; } = [];

    public ErrorLog Errors { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(Trace);
            services.AddSingleton<ILoggerProvider>(Errors);
            services.AddControllersWithViews().AddApplicationPart(typeof(TestApp).Assembly);
        });
    }

    public HttpClient CreateBrowser() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    public static async Task<HttpResponseMessage> SubmitBookAsync(HttpClient browser, string? name)
    {
        var token = AntiforgeryField().Match(await browser.GetStringAsync("/Books/Create")).Groups[1].Value;

        var fields = new Dictionary<string, string> { ["__RequestVerificationToken"] = token };
        if (name is not null)
        {
            fields["Name"] = name;
        }

        return await browser.PostAsync("/Books/Create", new FormUrlEncodedContent(fields));
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]*)\"")]
    private static partial Regex AntiforgeryField();
}

public sealed class ErrorLog : ILoggerProvider, ILogger
{
    public ConcurrentQueue<Exception> Exceptions { get; } = new();

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (IsEnabled(logLevel) && exception is not null)
        {
            Exceptions.Enqueue(exception);
        }
    }

    public void Dispose()
    {
    }
}
