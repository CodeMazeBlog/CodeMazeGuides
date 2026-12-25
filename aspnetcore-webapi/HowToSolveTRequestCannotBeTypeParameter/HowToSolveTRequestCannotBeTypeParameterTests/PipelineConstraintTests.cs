using HowToSolveTRequestCannotBeTypeParameter.Orders;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace HowToSolveTRequestCannotBeTypeParameterTests;

public class PipelineConstraintTests
{
    private class StrictBehaviour<TRequest, TResponse>(List<string> calls) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        public Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            calls.Add(typeof(TRequest).Name);

            return next();
        }
    }

    private class ListLoggerProvider(List<string> messages) : ILoggerProvider, ILogger
    {
        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            lock (messages)
            {
                messages.Add(formatter(state, exception));
            }
        }

        public void Dispose() { }
    }

    [Fact]
    public async Task WhenNotNullConstraintIsUsed_ThenBehaviourRunsForBothKindsOfRequests()
    {
        var messages = new List<string>();
        await using var factory = new WebApplicationFactory<GetOrderQuery>().WithWebHostBuilder(
            builder => builder.ConfigureLogging(logging => logging.AddProvider(new ListLoggerProvider(messages))));
        var client = factory.CreateClient();

        var order = await client.GetStringAsync("/orders/7");
        var response = await client.DeleteAsync("/orders/7");

        Assert.Equal("Order 7", order);
        Assert.True(response.IsSuccessStatusCode);
        Assert.Contains("Handling GetOrderQuery - GetOrderQuery { Id = 7 }", messages);
        Assert.Contains("Handled GetOrderQuery - Response: Order 7", messages);
        Assert.Contains("Handling CancelOrderCommand - CancelOrderCommand { Id = 7 }", messages);
        Assert.Contains("Handled CancelOrderCommand - Response: ()", messages);
    }

    [Fact]
    public async Task WhenIRequestConstraintIsUsed_ThenBehaviourIsSkippedForRequestWithoutResponse()
    {
        var calls = new List<string>();
        var services = new ServiceCollection();
        services.AddSingleton(calls);
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssemblyContaining<GetOrderQuery>();
            config.AddOpenBehavior(typeof(StrictBehaviour<,>));
        });
        await using var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        await sender.Send(new GetOrderQuery(7));
        await sender.Send(new CancelOrderCommand(7));

        Assert.Equal(["GetOrderQuery"], calls);
    }
}
