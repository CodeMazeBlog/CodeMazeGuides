using ChangeServiceLifetimeOfAlreadyRegisteredService;
using ChangeServiceLifetimeOfAlreadyRegisteredService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IService, DefaultService>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.ReplaceWithSingleton<IService, LocalDevelopmentService>();
}

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/use-service", (IService service) => Results.Ok());

app.Run();