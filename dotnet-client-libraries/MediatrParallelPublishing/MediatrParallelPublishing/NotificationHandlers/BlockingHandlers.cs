using MediatR;

namespace MediatrParallelPublishing.NotificationHandlers;

public sealed class FirstBlockingHandler : INotificationHandler<BlockingNotification>
{
    public Task Handle(BlockingNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine("FirstBlockingHandler: Start");
        Thread.Sleep(1000);
        Console.WriteLine($"FirstBlockingHandler: {notification.Message}");

        return Task.CompletedTask;
    }
}

public sealed class SecondBlockingHandler : INotificationHandler<BlockingNotification>
{
    public Task Handle(BlockingNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine("SecondBlockingHandler: Start");
        Thread.Sleep(1000);
        Console.WriteLine($"SecondBlockingHandler: {notification.Message}");

        return Task.CompletedTask;
    }
}
