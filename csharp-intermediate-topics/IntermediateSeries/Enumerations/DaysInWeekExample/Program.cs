namespace DaysInWeekExample;

class Program
{
    static void Main(string[] args)
    {
        DaysInWeek monday = DaysInWeek.Monday;

        Console.WriteLine(monday);

        PrintTypeOfDay(monday);
        PrintTypeOfDay(DaysInWeek.Sunday);

        Console.WriteLine((int)monday);
    }

    public static void PrintTypeOfDay(DaysInWeek day)
    {
        switch (day)
        {
            case DaysInWeek.Saturday:
            case DaysInWeek.Sunday:
                Console.WriteLine($"{day} is a weekend day");
                break;
            default:
                Console.WriteLine($"{day} is a working day");
                break;
        }
    }
}
