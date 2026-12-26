using MediatR;
using MediatR.NotificationPublishers;
using MediatrParallelPublishing;
using MediatrParallelPublishing.NotificationPublishers;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public class PublishingTests
{
    [Fact]
    public async Task GivenParallelPublisher_WhenHandlersAwait_ThenBothStartBeforeEitherFinishes()
    {
        var lines = await CaptureAsync(new TaskWhenAllPublisher(), new Notification("Hello"));

        Assert.Equal("FirstNotificationHandler: Start", lines[0]);
        Assert.Equal("SecondNotificationHandler: Start", lines[1]);
        Assert.Equal(4, lines.Length);
    }

    [Fact]
    public async Task GivenParallelPublisher_WhenHandlersBlock_ThenTheyRunOneAfterAnother()
    {
        var lines = await CaptureAsync(new TaskWhenAllPublisher(), new BlockingNotification("Hello"));

        string[] expected =
        [
            "FirstBlockingHandler: Start",
            "FirstBlockingHandler: Hello",
            "SecondBlockingHandler: Start",
            "SecondBlockingHandler: Hello"
        ];

        Assert.Equal(expected, lines);
    }

    [Fact]
    public async Task GivenParallelPublisher_WhenTwoHandlersThrow_ThenTheTaskHoldsBothAndTheLastHandlerFinishes()
    {
        Task? publishTask = null;

        var lines = await CaptureAsync(new TaskWhenAllPublisher(), async mediator =>
        {
            publishTask = mediator.Publish(new OrderPlaced(42));
            await Assert.ThrowsAsync<TimeoutException>(() => publishTask);
        });

        Assert.Equal(2, publishTask!.Exception!.InnerExceptions.Count);
        Assert.Equal(["Audit log written for order 42"], lines);
    }

    [Fact]
    public async Task GivenSequentialPublisher_WhenTheFirstHandlerThrows_ThenTheOthersNeverRun()
    {
        Task? publishTask = null;

        var lines = await CaptureAsync(new ForeachAwaitPublisher(), async mediator =>
        {
            publishTask = mediator.Publish(new OrderPlaced(42));
            await Assert.ThrowsAsync<InvalidOperationException>(() => publishTask);
        });

        Assert.Single(publishTask!.Exception!.InnerExceptions);
        Assert.Empty(lines);
    }

    [Fact]
    public async Task GivenMarkerPublisher_WhenTheNotificationIsMarked_ThenTheSecondHandlerDoesNotWait()
    {
        var gate = new TaskCompletionSource();
        var secondStarted = false;

        var publishTask = new MarkerPublisher().Publish(Executors(gate, () => secondStarted = true),
            new MarkedNotification(), CancellationToken.None);

        Assert.True(secondStarted);

        gate.SetResult();
        await publishTask;
    }

    [Fact]
    public async Task GivenMarkerPublisher_WhenTheNotificationIsNotMarked_ThenTheSecondHandlerWaits()
    {
        var gate = new TaskCompletionSource();
        var secondStarted = false;

        var publishTask = new MarkerPublisher().Publish(Executors(gate, () => secondStarted = true),
            new Notification("Hello"), CancellationToken.None);

        Assert.False(secondStarted);

        gate.SetResult();
        await publishTask;

        Assert.True(secondStarted);
    }

    private static NotificationHandlerExecutor[] Executors(TaskCompletionSource gate, Action onSecondStart) =>
    [
        new(new object(), (_, _) => gate.Task),
        new(new object(), (_, _) =>
        {
            onSecondStart();

            return Task.CompletedTask;
        })
    ];

    private static Task<string[]> CaptureAsync(INotificationPublisher publisher, INotification notification) =>
        CaptureAsync(publisher, mediator => mediator.Publish(notification));

    private static async Task<string[]> CaptureAsync(INotificationPublisher publisher, Func<IMediator, Task> act)
    {
        var services = new ServiceCollection();
        services.AddMediatR(c =>
        {
            c.RegisterServicesFromAssemblyContaining<Notification>();
            c.NotificationPublisher = publisher;
        });

        await using var serviceProvider = services.BuildServiceProvider();

        var originalOutput = Console.Out;
        var output = new StringWriter();
        Console.SetOut(TextWriter.Synchronized(output));

        try
        {
            await act(serviceProvider.GetRequiredService<IMediator>());
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        return output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }

    private sealed record MarkedNotification : IParallelNotification;
}
