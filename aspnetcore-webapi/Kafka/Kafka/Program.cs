using Confluent.Kafka;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var producerConfig = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    ClientId = "order-producer",
    EnableIdempotence = true
};

builder.Services.AddSingleton(_ =>
    new ProducerBuilder<string, string>(producerConfig).Build());

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
