namespace RunCodeInNewThreadConsoleApplication;

public static class ThreadExamples
{
    public static void StartAndWait()
    {
        Console.WriteLine($"{ThreadInfo.Log()} Before the start.");

        var thread = new Thread(DoWork);
        thread.Start();
        thread.Join();

        Console.WriteLine($"{ThreadInfo.Log()} After Join().");
    }

    private static void DoWork()
    {
        Console.WriteLine($"{ThreadInfo.Log()} Working...");
        Thread.Sleep(TimeSpan.FromSeconds(1));
    }

    public static bool HasPdfExtension(string fileName)
    {
        var isPdf = false;

        var thread = new Thread(() =>
        {
            isPdf = fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
        });

        thread.Start();
        thread.Join();

        return isPdf;
    }

    public static Thread StartInBackground()
    {
        var thread = new Thread(DoWork)
        {
            IsBackground = true
        };

        thread.Start();

        return thread;
    }

    public static Exception? CatchInsideTheThread()
    {
        Exception? error = null;

        var thread = new Thread(() =>
        {
            try
            {
                throw new InvalidOperationException("The signature is missing.");
            }
            catch (Exception exception)
            {
                error = exception;
            }
        });

        thread.Start();
        thread.Join();

        return error;
    }

    public static int StopWithToken(TimeSpan stopAfter)
    {
        using var source = new CancellationTokenSource(stopAfter);
        var token = source.Token;
        var checkedPages = 0;

        var thread = new Thread(() =>
        {
            while (!token.IsCancellationRequested)
            {
                checkedPages++;
                Thread.Sleep(100);
            }
        });

        thread.Start();
        thread.Join();

        return checkedPages;
    }
}
