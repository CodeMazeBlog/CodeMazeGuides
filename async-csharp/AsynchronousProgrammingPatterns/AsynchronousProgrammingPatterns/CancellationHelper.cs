namespace AsynchronousProgrammingPatterns;

public static class CancellationHelper
{
    public static async Task CancelLongRunningOperationAsync()
    {
        using var cancelToken = new CancellationTokenSource();
        var task = LongRunningOperationAsync(cancelToken.Token);

        // Requests cancellation
        cancelToken.Cancel();

        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("The operation was canceled.");
        }
    }

    public static async Task LongRunningOperationAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(3000, cancellationToken);
        // API call
    }
}
