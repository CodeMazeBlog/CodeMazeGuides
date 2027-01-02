var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<JobService>();

builder.Services.AddHangfire((provider, config) =>
{
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180);
    config.UseSimpleAssemblyNameTypeSerializer();
    config.UseRecommendedSerializerSettings();
    config.UseInMemoryStorage();

    config.UseFilter(new SkipConcurrentExecutionFilter(
        provider.GetRequiredService<ILogger<SkipConcurrentExecutionFilter>>()));
});
builder.Services.AddHangfireServer();

builder.Services.AddControllers();

var app = builder.Build();

app.MapHangfireDashboard();
app.MapControllers();

app.Run();