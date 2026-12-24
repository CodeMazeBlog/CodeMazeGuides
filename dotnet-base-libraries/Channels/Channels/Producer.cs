using System.Threading.Channels;

public class Producer
{
    private static readonly List<string> _todoItems = new()
    {
        "Make a coffee",
        "Read CodeMaze articles",
        "Go for a run",
        "Eat lunch"
    };
    private readonly ChannelWriter<string> _channelWriter;

    public Producer(ChannelWriter<string> channelWriter)
    {
        _channelWriter = channelWriter;
    }

    public async Task ProduceWorkAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            foreach (var todo in _todoItems)
            {
                await _channelWriter.WriteAsync(todo, cancellationToken);
                Console.WriteLine($"Added todo: '{todo}' to channel");
                await Task.Delay(500, cancellationToken);
            }

            _channelWriter.Complete();
        }
        catch (Exception ex)
        {
            _channelWriter.TryComplete(ex);
        }
    }
}
