using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AwaitTaskVsReturnTaskTests;

// Blocks a single-threaded context on a task, the way task.Result does on a UI thread,
// and reports whether the task finished within one second.
public class SynchronizationContextUnitTest
{
    [Fact]
    public void GivenSingleThreadedContext_WhenBlockingOnAwaitedWrapper_ThenDeadlocks()
    {
        Assert.False(CompletesWhenBlocked(ReadContentAwaitedAsync));
    }

    [Fact]
    public void GivenSingleThreadedContext_WhenBlockingOnReturnedWrapper_ThenStillDeadlocks()
    {
        Assert.False(CompletesWhenBlocked(ReadContentReturned));
    }

    [Fact]
    public void GivenInnerConfigureAwaitFalse_WhenBlockingOnReturnedWrapper_ThenCompletes()
    {
        Assert.True(CompletesWhenBlocked(ReadContentReturnedNoContext));
    }

    [Fact]
    public void GivenInnerConfigureAwaitFalse_WhenBlockingOnAwaitedWrapper_ThenDeadlocks()
    {
        Assert.False(CompletesWhenBlocked(ReadContentAwaitedNoContextAsync));
    }

    private static async Task<string> ReadContentTaskAsync()
    {
        await Task.Delay(20);

        return "Sample content";
    }

    private static async Task<string> ReadContentNoContextAsync()
    {
        await Task.Delay(20).ConfigureAwait(false);

        return "Sample content";
    }

    private static async Task<string> ReadContentAwaitedAsync() => await ReadContentTaskAsync();

    private static Task<string> ReadContentReturned() => ReadContentTaskAsync();

    private static Task<string> ReadContentReturnedNoContext() => ReadContentNoContextAsync();

    private static async Task<string> ReadContentAwaitedNoContextAsync() => await ReadContentNoContextAsync();

    private static bool CompletesWhenBlocked(Func<Task<string>> getTask)
    {
        var completed = false;
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new SingleThreadContext());
            var task = getTask();
            completed = task.Wait(TimeSpan.FromSeconds(1));
        });

        thread.Start();
        thread.Join();

        return completed;
    }

    private sealed class SingleThreadContext : SynchronizationContext
    {
        private readonly BlockingCollection<(SendOrPostCallback, object?)> _queue = new();

        // Continuations wait in the queue for the owning thread, which is blocked
        public override void Post(SendOrPostCallback d, object? state) => _queue.Add((d, state));
    }
}
