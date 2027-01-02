using System.Reflection;
using System.Text;
using AsynchronousProgrammingPatterns;
using AsynchronousProgrammingPatterns.Providers;

namespace Tests;

public class AsynchronousProgrammingPatternsUnitTest
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task WhenFileReadWithApm_ThenCallbackPrintsContent()
    {
        var writer = new SignalWriter();
        var original = Console.Out;
        Console.SetOut(writer);

        try
        {
            new ApmFileReader().BeginReadAsync();

            Assert.Contains("Name: Adam", await writer.Line.Task.WaitAsync(Timeout));
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    [Fact]
    public async Task WhenUserFetchedUsingEvent_ThenUserReturned()
    {
        var args = await FetchWithEventAsync(100, "request-1");

        Assert.Equal(100, args.Result.Id);
        Assert.Equal("Adam", args.Result.Name);
        Assert.Equal("request-1", args.UserState);
    }

    [Fact]
    public async Task WhenUserMissingUsingEvent_ThenErrorIsInTheEventArgs()
    {
        var args = await FetchWithEventAsync(999, null);

        Assert.IsType<InvalidOperationException>(args.Error);
        var exception = Assert.Throws<TargetInvocationException>(() => args.Result);
        Assert.Same(args.Error, exception.InnerException);
    }

    [Fact]
    public async Task WhenUserFetchedUsingTask_ThenUserReturned()
    {
        var userProvider = new TapUserProvider();

        var user = await userProvider.GetUserAsync(100);

        Assert.Equal(100, user.Id);
        Assert.Equal("Adam", user.Name);
    }

    [Fact]
    public async Task WhenUserMissingUsingTask_ThenAwaitThrows()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => new TapUserProvider().GetUserAsync(999));
    }

    [Fact]
    public async Task WhenOperationCanceled_ThenAwaitThrowsOperationCanceledException()
    {
        using var cancelToken = new CancellationTokenSource();
        var task = CancellationHelper.LongRunningOperationAsync(cancelToken.Token);

        cancelToken.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
        Assert.True(task.IsCanceled);
    }

    [Fact]
    public async Task WhenApmWrappedWithFromAsync_ThenBytesRead()
    {
        using var stream = File.OpenRead("user.txt");
        var buffer = new byte[1024];

        var bytesRead = await stream.ReadTaskAsync(buffer);

        Assert.Contains("Adam", Encoding.UTF8.GetString(buffer, 0, bytesRead));
    }

    [Fact]
    public async Task WhenEapWrappedAndCalledTwice_ThenEachTaskGetsItsOwnUser()
    {
        var provider = new EapUserProvider();

        var users = await Task.WhenAll(provider.GetUserTaskAsync(100), provider.GetUserTaskAsync(101))
            .WaitAsync(Timeout);

        Assert.Equal("Adam", users[0].Name);
        Assert.Equal("Eve", users[1].Name);
    }

    [Fact]
    public async Task WhenEapWrappedAndUserMissing_ThenAwaitThrowsOriginalException()
    {
        var provider = new EapUserProvider();

        await Assert.ThrowsAsync<InvalidOperationException>(() => provider.GetUserTaskAsync(999));
    }

    private static Task<GetUserCompletedEventArgs> FetchWithEventAsync(int userId, object? userState)
    {
        var completed = new TaskCompletionSource<GetUserCompletedEventArgs>();
        var userProvider = new EapUserProvider();
        userProvider.GetUserCompleted += (sender, args) => completed.SetResult(args);

        userProvider.GetUserAsync(userId, userState);

        return completed.Task.WaitAsync(Timeout);
    }

    private sealed class SignalWriter : StringWriter
    {
        public TaskCompletionSource<string> Line { get; } = new();

        public override void WriteLine(string? value) => Line.TrySetResult(value ?? "");
    }
}
