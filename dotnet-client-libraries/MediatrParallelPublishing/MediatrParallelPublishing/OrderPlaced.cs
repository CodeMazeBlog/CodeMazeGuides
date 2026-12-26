using MediatR;

namespace MediatrParallelPublishing;

public sealed record OrderPlaced(int OrderId) : INotification;
