using System.Globalization;

namespace UsingWhenInExceptionHandlingInCsharp;

public class Application
{
    public static void Interface()
    {
        try
        {
            Console.WriteLine("Please enter your 8-digit special number");
            ConvertToInt(Console.ReadLine()!);

            Console.WriteLine("Would you like to be part of a lottery? True or False");
            ConvertToBool(Console.ReadLine()!);

            Console.WriteLine("Please enter date of birth (Format => Friday, April 10, 2009)");
            ConvertToDateTime(Console.ReadLine()!);

            Console.WriteLine("Please enter your guid password");
            ConvertToGuid(Console.ReadLine()!);
        }
        catch (FormatException ex) when (ex.Message.Contains("was not in a correct format"))
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Special number error");
            throw;
        }
        catch (FormatException ex) when (ex.Message.Contains("not recognized as a valid Boolean"))
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Lottery participant error");
            throw;
        }
        catch (FormatException ex) when (ex.Message.Contains("not recognized as a valid DateTime"))
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Date of birth error");
            throw;
        }
        catch (FormatException ex) when (ex.Message.Contains("Guid"))
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Guid error");
            throw;
        }
    }

    public static int ConvertToInt(string num) => Convert.ToInt32(num);

    public static bool ConvertToBool(string num) => bool.Parse(num);

    public static DateTime ConvertToDateTime(string num) =>
        DateTime.ParseExact(num.Trim(), "D", new CultureInfo("en-US"));

    public static Guid ConvertToGuid(string num) => Guid.Parse(num.Trim());

    public static void InterfaceTwo()
    {
        try
        {
            Console.WriteLine("Please enter your 8-digit special number");
            ConvertToInt(Console.ReadLine()!);

            Console.WriteLine("Would you like to be part of a lottery? True or False");
            ConvertToBool(Console.ReadLine()!);
        }
        catch (FormatException ex) when (ex.Message.Contains("correct format") || ex.Message.Contains("valid Boolean"))
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Error!!");
            throw;
        }
    }
}
