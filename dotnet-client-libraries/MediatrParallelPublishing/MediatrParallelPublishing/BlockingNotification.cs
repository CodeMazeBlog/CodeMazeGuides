using MediatR;

namespace MediatrParallelPublishing;

public sealed record BlockingNotification(string Message) : INotification;
