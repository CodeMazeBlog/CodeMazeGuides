using BrighterExample.Common;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddBrighter()
    .AutoFromAssemblies([typeof(PingCommand).Assembly]);

var app = builder.Build();

app.MapGet("/ping", (IAmACommandProcessor commandProcessor) =>
{
    commandProcessor.Send(new PingCommand());

    return Results.Ok();
});

app.MapGet("/ping-async", async (IAmACommandProcessor commandProcessor) =>
{
    await commandProcessor.SendAsync(new PingAsyncCommand());

    return Results.Ok();
});

app.Run();
