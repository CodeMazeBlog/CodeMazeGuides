using System.Threading.Channels;

public class Consumer
{
    private readonly ChannelReader<string> _channelReader;

    public Consumer(ChannelReader<string> channelReader)
    {
        _channelReader = channelReader;
    }

    public async Task ConsumeWorkAsync(CancellationToken cancellationToken = default)
    {
        await foreach (var todo in _channelReader.ReadAllAsync(cancellationToken))
        {
            Console.WriteLine($"Completing todo: {todo}");
            await Task.Delay(2000, cancellationToken);
        }

        Console.WriteLine("All items read");
    }
}
