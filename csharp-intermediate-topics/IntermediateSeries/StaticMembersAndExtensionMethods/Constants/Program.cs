namespace Constants;

class Program
{
    public const int ConstNumber = 256;

    static void Main(string[] args)
    {
        Console.WriteLine(ConstNumber);

        const string Greeting = "Hello"; //local constant
        Console.WriteLine(Greeting);

        Console.WriteLine(TimeConstants.DaysInWeek);
        Console.WriteLine(TimeConstants.HoursInWeek);
    }
}
