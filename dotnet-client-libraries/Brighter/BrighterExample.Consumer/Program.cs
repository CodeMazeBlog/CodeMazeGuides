using BrighterExample.Common;
using Paramore.Brighter;
using Paramore.Brighter.MessagingGateway.RMQ.Async;
using Paramore.Brighter.ServiceActivator.Extensions.DependencyInjection;
using Paramore.Brighter.ServiceActivator.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

var subscriptions = new Subscription[]
{
    new RmqSubscription<PingEvent>(
        new SubscriptionName("ping.consumer"),
        new ChannelName("ping.event"),
        new RoutingKey("ping.event"),
        isDurable: true,
        messagePumpType: MessagePumpType.Reactor
    )
};

var rmqConnection = new RmqMessagingGatewayConnection
{
    AmpqUri = new AmqpUriSpecification(new Uri("amqp://guest:guest@localhost:5672")),
    Exchange = new Exchange("ping.exchange")
};

var rmqMessageConsumerFactory = new RmqMessageConsumerFactory(rmqConnection);

builder.Services
    .AddConsumers(options =>
    {
        options.Subscriptions = subscriptions;
        options.DefaultChannelFactory = new ChannelFactory(rmqMessageConsumerFactory);
    })
    .AutoFromAssemblies([typeof(PingEvent).Assembly]);

builder.Services.AddHostedService<ServiceActivatorHostedService>();

var app = builder.Build();

app.Run();
