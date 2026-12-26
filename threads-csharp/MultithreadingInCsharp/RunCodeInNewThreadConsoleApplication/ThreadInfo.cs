namespace RunCodeInNewThreadConsoleApplication;

public static class ThreadInfo
{
    public static string Log()
    {
        var thread = Thread.CurrentThread;

        return $"Thread [{thread.ManagedThreadId}] ThreadPool: {thread.IsThreadPoolThread}:";
    }
}
