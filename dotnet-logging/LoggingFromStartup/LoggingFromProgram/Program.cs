var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.Logger.LogInformation("This is an informational log from Program.cs");

app.MapControllers();

app.MapGet("/TestLog", (ILogger<Program> logger) =>
{
    logger.LogInformation("Testing logging from Minimal API endpoint in Program.cs");

    return "Testing";
});

app.Run();
