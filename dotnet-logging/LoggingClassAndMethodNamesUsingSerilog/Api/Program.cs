using Api;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Debug()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
        .Enrich.FromLogContext()
        .WriteTo.Console(new CustomJsonFormatter());
});

builder.Services.AddOpenApi();

var app = builder.Build();

using var logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate: "[{SourceContext}] {Message}{NewLine}")
    .CreateLogger();

logger.Information("No source");
logger.ForContext<WeatherForecastEndpoint>().Information("Source from the class");
logger.ForContext("SourceContext", "Billing").Information("Source from a string");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/weatherforecast", new WeatherForecastEndpoint().GetWeatherForecast)
    .WithName("GetWeatherForecast");

app.Run();
