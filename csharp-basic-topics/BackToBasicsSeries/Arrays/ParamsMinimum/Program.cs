namespace ParamsMinimum;

class Program
{
    public static void TestMethod(params int[] numbers)
    {
        Console.WriteLine($"The method received {numbers.Length} numbers");
    }

    public static void PrintMin(params int[] numbers)
    {
        if (numbers.Length == 0)
        {
            Console.WriteLine("There are no numbers to compare");
            return;
        }

        int min = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (min > numbers[i])
            {
                min = numbers[i];
            }
        }

        Console.WriteLine(min);
    }

    static void Main(string[] args)
    {
        TestMethod(1, 2, 3);

        PrintMin(49, 58, 12, 98, 47, 13);
        PrintMin();
    }
}
