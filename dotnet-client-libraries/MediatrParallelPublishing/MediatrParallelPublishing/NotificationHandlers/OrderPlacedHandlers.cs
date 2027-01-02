using MediatR;

namespace MediatrParallelPublishing.NotificationHandlers;

public sealed class SendReceiptHandler : INotificationHandler<OrderPlaced>
{
    public async Task Handle(OrderPlaced notification, CancellationToken cancellationToken)
    {
        await Task.Delay(200, cancellationToken);
        throw new InvalidOperationException("The mail server is down.");
    }
}

public sealed class UpdateStockHandler : INotificationHandler<OrderPlaced>
{
    public async Task Handle(OrderPlaced notification, CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken);
        throw new TimeoutException("The stock service didn't answer.");
    }
}

public sealed class WriteAuditLogHandler : INotificationHandler<OrderPlaced>
{
    public async Task Handle(OrderPlaced notification, CancellationToken cancellationToken)
    {
        await Task.Delay(300, cancellationToken);
        Console.WriteLine($"Audit log written for order {notification.OrderId}");
    }
}
