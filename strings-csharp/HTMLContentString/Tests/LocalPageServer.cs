using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Tests;

public sealed class LocalPageServer : IAsyncLifetime
{
    public const string Page = """
        <!DOCTYPE html>
        <html lang="en">
        <head><meta charset="utf-8"><title>Fruit Café</title></head>
        <body><h1>Welcome to the Café</h1></body>
        </html>
        """;

    private WebApplication _app = null!;

    public string Url => _app.Urls.First();

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        _app = builder.Build();
        _app.MapGet("/", async (HttpContext context) =>
        {
            context.Response.ContentType = "text/html";
            await context.Response.Body.WriteAsync(Encoding.UTF8.GetBytes(Page));
        });

        await _app.StartAsync();
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();
}
