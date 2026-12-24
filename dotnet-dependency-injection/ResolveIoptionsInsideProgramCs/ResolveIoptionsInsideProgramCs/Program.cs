using ResolveIoptionsInsideProgramCs.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.RegisterAndResolveOptionsThroughServiceImplementationFactoryDelegate();

var app = builder.Build();

var resolvedOptions = app.GetSettingsAfterBuild();
Console.WriteLine(resolvedOptions.Value.ImportantSetting);

app.MapControllers();
app.Run();
