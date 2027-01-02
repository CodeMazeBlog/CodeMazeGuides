namespace Try_Catch;

public class TryCatchSampleSetup
{
    public void MultipleCatchSetup()
    {
        try
        {
            var counter = new int[5];
            counter[10] = 12;
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"First catch: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Last catch: {ex.Message}");
        }
    }

    public int ParseCounter(string input)
    {
        try
        {
            return int.Parse(input);
        }
        catch (FormatException)
        {
            Console.WriteLine("The counter is not a number.");
            throw;
        }
        catch (OverflowException ex)
        {
            throw new ArgumentException("The counter does not fit in an int.", ex);
        }
    }

    public void FinallySetup(int divider)
    {
        try
        {
            Console.WriteLine("try: starting the report");
            Console.WriteLine($"try: the result is {3000 / divider}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"catch: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("finally: closing the report");
        }
    }

    public void NestedCatchSetup(int divider)
    {
        try
        {
            try
            {
                var array = new int[5];
                var index = 100 / divider;
                array[index] = 12;
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Inner catch: {ex.Message}");
            }

            Console.WriteLine("The outer try block continues.");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Outer catch: {ex.Message}");
        }
    }

    public void GeneralCatchSetup(int divider)
    {
        try
        {
            Console.WriteLine(3000 / divider);
            Math.Sign(double.NaN);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"First catch: {ex.Message}");
        }
        catch
        {
            Console.WriteLine("Last catch: something else went wrong.");
        }
    }

    public void GeneralCatchSetupWithDefaultExceptionParameter(int divider)
    {
        try
        {
            Console.WriteLine(3000 / divider);
            Math.Sign(double.NaN);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"First catch: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Last catch: {ex.Message}");
        }
    }

    public string ExceptionFilterSetup(string[] words, int index)
    {
        try
        {
            return words[index];
        }
        catch (IndexOutOfRangeException ex) when (index < 0)
        {
            throw new ArgumentException("The index cannot be negative.", ex);
        }
        catch (IndexOutOfRangeException ex)
        {
            throw new ArgumentException("The index must be smaller than the number of words.", ex);
        }
    }
}
