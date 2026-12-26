using MediatR;

namespace HowToSolveTRequestCannotBeTypeParameter.Orders;

public record CancelOrderCommand(int Id) : IRequest;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand>
{
    public Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
