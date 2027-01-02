namespace AsynchronousProgrammingPatterns;

public static class DelegateBeginInvokeHelper
{
    public static void InvokeAndPrintError()
    {
        Func<int, int> square = number => number * number;

        try
        {
            square.BeginInvoke(5, null, null); // throws on modern .NET
        }
        catch (PlatformNotSupportedException e)
        {
            Console.WriteLine($"{e.GetType()}: {e.Message}");
        }
    }
}
