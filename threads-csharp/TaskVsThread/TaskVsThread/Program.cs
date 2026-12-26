using TaskVsThread;

CarBuildingWithThread.Build(300, 4);
await CarBuildingWithTask.BuildAsync(300, 4);
Console.WriteLine("Both cars passed the test");

try
{
    await CarBuildingWithTask.BuildAsync(100, 2);
}
catch (ArgumentException exc)
{
    Console.WriteLine(exc.Message);
}

var thread = new Thread(() => PrintThreadInfo("Thread.Start()"));
thread.Start();
thread.Join();

await Task.Run(() => PrintThreadInfo("Task.Run()"));

await Task.Factory.StartNew(
    () => PrintThreadInfo("LongRunning task"),
    TaskCreationOptions.LongRunning
);

static void PrintThreadInfo(string startedBy)
{
    var current = Thread.CurrentThread;
    Console.WriteLine($"{startedBy}: pool thread {current.IsThreadPoolThread}, background {current.IsBackground}");
}
