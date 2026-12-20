using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();

builder.Services.AddHostedService<SlowExecuteService>();
builder.Services.AddHostedService<SlowStartService>();

using var host = builder.Build();

Clock.Log("Host starting");
await host.StartAsync();
Clock.Log("Host started");
await host.StopAsync();

public static class Clock
{
    private static readonly Stopwatch Watch = Stopwatch.StartNew();

    public static void Log(string message) =>
        Console.WriteLine($"{Watch.ElapsedMilliseconds,5} ms  {message}");
}
