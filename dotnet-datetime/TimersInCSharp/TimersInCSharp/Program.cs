using System.Timers;
using Timer = System.Timers.Timer;

var timer = new Timer(2000);
timer.Elapsed += OnEventExecution;
timer.Start();

Console.ReadLine();

static void OnEventExecution(object? sender, ElapsedEventArgs eventArgs)
{
    Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
}
