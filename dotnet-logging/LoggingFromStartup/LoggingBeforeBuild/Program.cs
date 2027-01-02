using var loggerFactory = LoggerFactory.Create(logging => logging.AddConsole());
var startupLogger = loggerFactory.CreateLogger<Program>();

try
{
    startupLogger.LogInformation("Creating the application builder");
    var builder = WebApplication.CreateBuilder(args);

    if (builder.Configuration.GetConnectionString("Default") is null)
    {
        throw new InvalidOperationException("The connection string 'Default' is missing.");
    }

    startupLogger.LogInformation("Building the application");
    var app = builder.Build();

    app.MapGet("/", () => "The application is running");

    app.Run();
}
catch (Exception exception)
{
    startupLogger.LogCritical(exception, "The application stopped because of an exception");
    Environment.ExitCode = 1;
}
