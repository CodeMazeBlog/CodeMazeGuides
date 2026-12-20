using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;

namespace UsingWhenInExceptionHandlingInCsharp;

public static class FilterBehavior
{
    public static string ReadIntFormatMessage(string text)
    {
        try
        {
            return Convert.ToInt32(text).ToString();
        }
        catch (FormatException ex)
        {
            return ex.Message;
        }
    }

    public static string HandleNotFound(HttpStatusCode status)
    {
        try
        {
            throw new HttpRequestException("The request failed", null, status);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return "No such order, we show an empty list";
        }
    }

    public static List<string> CompareStacks()
    {
        var log = new List<string>();

        try
        {
            ParseOrderId("A-17");
        }
        catch (FormatException) when (Record(log, "filter"))
        {
            Record(log, "catch");
        }

        return log;
    }

    private static bool Record(List<string> log, string place)
    {
        var onStack = new StackTrace().ToString().Contains(nameof(ParseOrderId));
        log.Add($"{place}: ParseOrderId on the stack = {onStack}");

        return true;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ParseOrderId(string text) => int.Parse(text);

    public static List<string> LogWithoutCatching()
    {
        var log = new List<string>();

        try
        {
            try
            {
                ParseOrderId("A-17");
            }
            catch (FormatException ex) when (LogAndContinue(log, ex))
            {
                log.Add("inner catch");
            }
        }
        catch (FormatException)
        {
            log.Add("outer catch");
        }

        return log;
    }

    private static bool LogAndContinue(List<string> log, Exception ex)
    {
        log.Add($"logged: {ex.Message}");

        return false;
    }

    public static List<string> FilterThatThrows()
    {
        var log = new List<string>();

        try
        {
            try
            {
                ParseOrderId("A-17");
            }
            catch (FormatException ex) when (ex.Data["OrderId"]!.ToString() == "A-17")
            {
                log.Add("inner catch");
            }
        }
        catch (Exception ex)
        {
            log.Add($"outer catch: {ex.GetType().Name}");
        }

        return log;
    }
}
