using MediatR;

namespace HowToSolveTRequestCannotBeTypeParameter.Orders;

public record GetOrderQuery(int Id) : IRequest<string>;

public class GetOrderHandler : IRequestHandler<GetOrderQuery, string>
{
    public Task<string> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        => Task.FromResult($"Order {request.Id}");
}
