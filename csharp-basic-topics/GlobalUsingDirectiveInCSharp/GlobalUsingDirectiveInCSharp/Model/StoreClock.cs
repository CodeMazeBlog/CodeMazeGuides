using Timer = System.Timers.Timer;

namespace GlobalUsingDirectiveInCSharp.Model;

public static class StoreClock
{
    public static Timer CreateClosingReminder() => new Timer(TimeSpan.FromMinutes(5));
}
