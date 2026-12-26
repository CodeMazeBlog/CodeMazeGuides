using Rebus.Bus;
using Rebus.Config;
using Rebus.Persistence.InMem;
using Rebus.Retry.Simple;
using Rebus.Routing.TypeBased;
using RebusSagaPattern.Repositories;
using RebusSagaPattern.Sagas.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IOrderRepository, OrderRepository>();

builder.Services.AddRebus(configure => configure
    .Routing(routing => routing.TypeBased().MapAssemblyOf<Program>("Rebus.OrderQueue"))
    .Transport(transport =>
        transport.UseRabbitMq(
            builder.Configuration.GetConnectionString("RabbitMq"),
            "Rebus.OrderQueue"))
    .Options(options => options.RetryStrategy(secondLevelRetriesEnabled: true))
    .Sagas(saga => saga.StoreInMemory())
);

builder.Services.AutoRegisterHandlersFromAssemblyOf<Program>();

var app = builder.Build();

app.MapPost("/api/orders", async (IBus bus) =>
{
    var orderId = Guid.NewGuid();
    await bus.Send(new PlaceOrderCommand { OrderId = orderId });

    return Results.Accepted($"/api/orders/{orderId}", new { orderId });
});

app.MapPost("/api/orders/{orderId:guid}/payment",
    async (Guid orderId, IOrderRepository orderRepository, IBus bus) =>
{
    if (orderRepository.GetOrderById(orderId) is null)
    {
        return Results.NotFound();
    }

    await bus.Send(new ProcessPaymentCommand { OrderId = orderId });

    return Results.Accepted($"/api/orders/{orderId}");
});

app.MapGet("/api/orders/{orderId:guid}", (Guid orderId, IOrderRepository orderRepository) =>
    orderRepository.GetOrderById(orderId) is { } order
        ? Results.Ok(order)
        : Results.NotFound());

app.Run();
