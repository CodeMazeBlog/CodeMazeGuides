using BrighterExample.Common;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.MessagingGateway.RMQ.Async;

var builder = WebApplication.CreateBuilder(args);

var rmqConnection = new RmqMessagingGatewayConnection
{
    AmpqUri = new AmqpUriSpecification(new Uri("amqp://guest:guest@localhost:5672")),
    Exchange = new Exchange("ping.exchange")
};

var rmqProducerRegistry = new RmqProducerRegistryFactory(
    rmqConnection,
    [new RmqPublication<PingEvent> { Topic = new RoutingKey("ping.event") }]
).Create();

builder.Services
    .AddBrighter()
    .AddProducers(options => options.ProducerRegistry = rmqProducerRegistry)
    .AutoFromAssemblies([typeof(PingEvent).Assembly]);

var app = builder.Build();

app.MapGet("/produce", (IAmACommandProcessor commandProcessor) =>
{
    commandProcessor.Post(new PingEvent());

    return Results.Ok();
});

app.Run();
