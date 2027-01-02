var builder = WebApplication.CreateBuilder(args);

// Accessing IConfiguration and IWebHostEnvironment from the builder
IConfiguration configuration = builder.Configuration;
IWebHostEnvironment environment = builder.Environment;

var baseUrl = configuration["WeatherApi:BaseUrl"]
    ?? throw new InvalidOperationException("The setting 'WeatherApi:BaseUrl' is missing.");
var timeoutInSeconds = configuration.GetValue("WeatherApi:TimeoutInSeconds", 30);

builder.Services.AddHttpClient("WeatherApi", client =>
{
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(timeoutInSeconds);
});

builder.Services.AddControllers();

var app = builder.Build();

app.Logger.LogInformation("{Environment}: {BaseUrl}, {Timeout} seconds",
    environment.EnvironmentName, baseUrl, timeoutInSeconds);

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapGet("/weather-api", () => app.Configuration["WeatherApi:BaseUrl"]);
}

app.Run();
