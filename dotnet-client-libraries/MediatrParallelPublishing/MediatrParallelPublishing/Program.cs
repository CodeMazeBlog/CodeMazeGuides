using MediatR;
using MediatR.NotificationPublishers;
using MediatrParallelPublishing;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddMediatR(c =>
{
    c.RegisterServicesFromAssemblyContaining<Program>();
    c.NotificationPublisher = new TaskWhenAllPublisher();
});

var serviceProvider = services.BuildServiceProvider();

var mediator = serviceProvider.GetRequiredService<IMediator>();

await mediator.Publish(new Notification("Hello, World!"));

await mediator.Publish(new BlockingNotification("Hello, World!"));

var publishTask = mediator.Publish(new OrderPlaced(42));

try
{
    await publishTask;
}
catch (Exception exception)
{
    Console.WriteLine($"Caught: {exception.Message}");
    Console.WriteLine($"Failed handlers: {publishTask.Exception?.InnerExceptions.Count}");
}
