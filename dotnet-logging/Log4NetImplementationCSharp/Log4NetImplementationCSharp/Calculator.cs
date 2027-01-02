using log4net;

namespace LoggingInCSharp;

public static class Calculator
{
    private static readonly ILog log = LogManager.GetLogger(typeof(Calculator));

    public static int Add(int a, int b)
    {
        log.DebugFormat("Adding {0} and {1}", a, b);

        int result = a + b;

        log.Info($"Result of {a} + {b} = {result}");

        return result;
    }

    public static int Subtract(int a, int b)
    {
        log.DebugFormat("Subtracting {0} from {1}", b, a);

        if (b > a)
        {
            log.Warn($"Subtraction may result in a negative number: {a} - {b}");
        }

        int result = a - b;

        log.Info($"Result of {a} - {b} = {result}");

        return result;
    }

    public static int Multiply(int a, int b)
    {
        log.DebugFormat("Multiplying {0} and {1}", a, b);

        int result = a * b;

        if (result == 0)
        {
            log.Warn($"Multiplication resulted in zero: {a} * {b}");
        }
        else if (result < 0)
        {
            log.Warn($"Multiplication resulted in a negative number: {a} * {b} = {result}");
        }

        log.Info($"Result of {a} * {b} = {result}");

        return result;
    }

    public static int Divide(int a, int b)
    {
        log.DebugFormat("Dividing {0} by {1}", a, b);

        if (b == 0)
        {
            log.Error("Division by zero attempted");
            throw new DivideByZeroException("Cannot divide by zero");
        }

        int result = a / b;

        log.Info($"Result of {a} / {b} = {result}");

        return result;
    }
}
