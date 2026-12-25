using System.Diagnostics;
using System.Timers;
using Timer = System.Timers.Timer;

// The other examples from the article, one method each.
// Call one from Program.cs, for example:
// TimerDemos.RunOverlappingHandler(TimeSpan.FromSeconds(3));
public static class TimerDemos
{
    public static void RunOnce(TimeSpan runFor)
    {
        var timer = new Timer(2000);
        timer.Elapsed += OnEventExecution;
        timer.AutoReset = false;  // Disable recurrent events.
        timer.Start();

        Thread.Sleep(runFor);
        timer.Dispose();
    }

    public static void RunLambdaHandler(TimeSpan runFor)
    {
        var timer = new Timer(2000);

        timer.Elapsed += (sender, eventArgs) =>
        {
            Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
        };

        timer.Start();

        Thread.Sleep(runFor);
        timer.Dispose();
    }

    public static void RunAsyncHandler(TimeSpan runFor)
    {
        var timer = new Timer(2000);

        timer.Elapsed += async (sender, eventArgs) =>
        {
            await Console.Out.WriteLineAsync($"Elapsed event at {eventArgs.SignalTime:G}");
        };

        timer.Start();

        Thread.Sleep(runFor);
        timer.Dispose();
    }

    // The timer swallows the exception and keeps raising Elapsed.
    public static void RunThrowingHandler(TimeSpan runFor)
    {
        var timer = new Timer(2000);

        timer.Elapsed += (sender, eventArgs) =>
        {
            Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
            throw new Exception();
        };

        timer.Start();

        Thread.Sleep(runFor);
        timer.Dispose();
    }

    // Warning: the exception escapes an async void handler and ends the process.
    public static void RunThrowingAsyncHandler(TimeSpan runFor)
    {
        var timer = new Timer(2000);

        timer.Elapsed += async (sender, eventArgs) =>
        {
            await Task.Run(() => Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}"));
            throw new Exception();
        };

        timer.Start();

        Thread.Sleep(runFor);
        timer.Dispose();
    }

    public static void RunUsingBlock()
    {
        using (var timer = new Timer(2000))
        {
            timer.Elapsed += (sender, eventArgs) =>
            {
                Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
            };

            timer.Start();
            Console.ReadLine();  // Avoids ending the timer's scope too soon
        }
    }

    // The handler takes longer than the interval, so runs overlap on different threads.
    public static void RunOverlappingHandler(TimeSpan runFor)
    {
        var timer = new Timer(500);

        timer.Elapsed += (sender, eventArgs) =>
        {
            var threadId = Environment.CurrentManagedThreadId;
            Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} Started on thread {threadId}");
            Thread.Sleep(1200); // Simulates slow work
            Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} Finished on thread {threadId}");
        };

        timer.Start();

        Thread.Sleep(runFor);
        timer.Stop();
    }

    // AutoReset = false plus a restart in finally: one run at a time.
    public static void RunNonOverlappingHandler(TimeSpan runFor)
    {
        var timer = new Timer(500);
        timer.AutoReset = false;

        timer.Elapsed += (sender, eventArgs) =>
        {
            try
            {
                var threadId = Environment.CurrentManagedThreadId;
                Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} Started on thread {threadId}");
                Thread.Sleep(1200); // Simulates slow work
                Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} Finished on thread {threadId}");
            }
            finally
            {
                timer.Start();
            }
        };

        timer.Start();

        Thread.Sleep(runFor);
        timer.Dispose(); // Stop() alone would be undone by the restart in finally
    }

    public static void RunThreadingTimer(TimeSpan runFor)
    {
        using var timer = new System.Threading.Timer(
            callback: _ => Console.WriteLine($"Callback at {DateTime.Now:HH:mm:ss}"),
            state: null,
            dueTime: TimeSpan.Zero,
            period: TimeSpan.FromSeconds(2));

        Thread.Sleep(runFor);
    }

    public static void RunStopwatch()
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        Thread.Sleep(100);

        stopwatch.Stop();

        Console.WriteLine($"Total milliseconds: {stopwatch.Elapsed.TotalMilliseconds:F4}"); // Total milliseconds: 112.2606
        Console.WriteLine($"Total seconds: {stopwatch.Elapsed.TotalSeconds:F4}"); // Total seconds: 0.1123
        Console.WriteLine($"Total minutes: {stopwatch.Elapsed.TotalMinutes:F4}"); // Total minutes: 0.0019
    }

    static void OnEventExecution(object? sender, ElapsedEventArgs eventArgs)
    {
        Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
    }
}
