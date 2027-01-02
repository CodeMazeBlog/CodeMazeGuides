namespace EnumerationValues;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine((int)DaysInWeek.Monday);
        Console.WriteLine((int)DaysInWeek.Sunday);

        DaysInWeek thirdDay = (DaysInWeek)3;
        Console.WriteLine(thirdDay);

        DaysInWeek unknownDay = (DaysInWeek)8;
        Console.WriteLine(unknownDay);
    }
}
