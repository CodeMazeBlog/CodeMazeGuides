using MediatR;
using MediatR.NotificationPublishers;

namespace MediatrParallelPublishing.NotificationPublishers;

public interface IParallelNotification : INotification;

public sealed class MarkerPublisher : INotificationPublisher
{
    private readonly ForeachAwaitPublisher _sequential = new();
    private readonly TaskWhenAllPublisher _parallel = new();

    public Task Publish(IEnumerable<NotificationHandlerExecutor> handlerExecutors, INotification notification,
        CancellationToken cancellationToken)
    {
        INotificationPublisher publisher = notification is IParallelNotification ? _parallel : _sequential;

        return publisher.Publish(handlerExecutors, notification, cancellationToken);
    }
}
