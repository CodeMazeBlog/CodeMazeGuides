using System.Collections.Concurrent;

namespace RunAsyncMethodSynchronously;

public class SingleThreadSynchronizationContext : SynchronizationContext
{
    public BlockingCollection<Action> Queue { get; } = new();

    public override void Post(SendOrPostCallback callback, object state)
        => Queue.Add(() => callback(state));
}
