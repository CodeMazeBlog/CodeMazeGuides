using BrighterExample.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.Observability;
using Paramore.Brighter.ServiceActivator.Extensions.DependencyInjection;
using Paramore.Brighter.ServiceActivator.Extensions.Hosting;
using Xunit;

namespace BrighterExample.Consumer.Tests;

public class RecordingPingEventHandler : RequestHandler<PingEvent>
{
    public static TaskCompletionSource<PingEvent> Received { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public override PingEvent Handle(PingEvent pingEvent)
    {
        Received.TrySetResult(pingEvent);

        return base.Handle(pingEvent);
    }
}

public class PingEventConsumerTests
{
    [Fact]
    public async Task GivenPingEvent_WhenPosted_ThenConsumerReceivesIt()
    {
        var bus = new InternalBus();
        var topic = new RoutingKey("ping.event");
        var builder = Host.CreateApplicationBuilder();

        builder.Services
            .AddConsumers(options =>
            {
                options.Subscriptions =
                [
                    new InMemorySubscription<PingEvent>(
                        new SubscriptionName("ping.consumer"),
                        new ChannelName("ping.event"),
                        topic,
                        messagePumpType: MessagePumpType.Reactor)
                ];
                options.DefaultChannelFactory = new InMemoryChannelFactory(bus, TimeProvider.System);
            })
            .AddProducers(options =>
                options.ProducerRegistry = new InMemoryProducerRegistryFactory(
                    bus,
                    [new Publication { Topic = topic, RequestType = typeof(PingEvent) }],
                    InstrumentationOptions.None
                ).Create())
            .AutoFromAssemblies([typeof(PingEvent).Assembly]);

        builder.Services.AddHostedService<ServiceActivatorHostedService>();

        using var host = builder.Build();
        await host.StartAsync();

        var pingEvent = new PingEvent();
        host.Services.GetRequiredService<IAmACommandProcessor>().Post(pingEvent);

        var received = await RecordingPingEventHandler.Received.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await host.StopAsync();

        Assert.NotSame(pingEvent, received);
        Assert.Equal(pingEvent.Id, received.Id);
        Assert.Equal(pingEvent.Content, received.Content);
    }
}
