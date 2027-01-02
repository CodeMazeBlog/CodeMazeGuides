using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Shared;

namespace OrderConfirmationService;

public class ConsumerService(IConsumer<string, string> consumer) : BackgroundService
{
    private readonly IConsumer<string, string> _consumer = consumer;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe("order-events");

        return Task.Run(() => ConsumeOrders(stoppingToken), stoppingToken);
    }

    private void ConsumeOrders(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);

                    var orderDetails = JsonSerializer.Deserialize<OrderDetails>(consumeResult.Message.Value);

                    Console.WriteLine($"Received message: " +
                        $"Order Id: {orderDetails?.OrderId}, Product name: {orderDetails?.ProductName}, " +
                        $"Price: {orderDetails?.Price}, Order date: {orderDetails?.OrderDate}");
                }
                catch (ConsumeException ex)
                {
                    Console.WriteLine($"Error consuming message: {ex.Error.Reason}");
                }
            }
        }
        finally
        {
            _consumer.Close();
        }
    }
}
