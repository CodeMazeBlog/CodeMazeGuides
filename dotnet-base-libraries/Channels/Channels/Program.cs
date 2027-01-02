using System.Threading.Channels;

var boundedChannel = Channel.CreateBounded<string>(new BoundedChannelOptions(1)
{
    FullMode = BoundedChannelFullMode.Wait
});

var producer = new Producer(boundedChannel.Writer);
var consumer = new Consumer(boundedChannel.Reader);

using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(3));

var producing = Task.Run(() => producer.ProduceWorkAsync(cancellation.Token));

try
{
    await consumer.ConsumeWorkAsync(cancellation.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Stopped before all the items were done");
}

await producing;
