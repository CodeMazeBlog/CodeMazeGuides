using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderConfirmationService;

var consumerConfig = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "order-consumer",
    AutoOffsetReset = AutoOffsetReset.Earliest
};

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(_ =>
    new ConsumerBuilder<string, string>(consumerConfig).Build());
builder.Services.AddHostedService<ConsumerService>();

var host = builder.Build();

await host.RunAsync();
