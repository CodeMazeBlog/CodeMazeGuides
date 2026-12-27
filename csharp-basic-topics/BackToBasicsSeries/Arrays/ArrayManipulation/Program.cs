namespace ArrayManipulation;

class Program
{
    public static void DeclareAndAllocate()
    {
        int[] numbers;
        Pen[] pens;

        numbers = new int[5];
        pens = new Pen[5];

        Console.WriteLine(numbers[0]);
        Console.WriteLine(pens[0] == null);
    }

    public static void DeclareAllocateAndInitialize()
    {
        int[] arrayExample = new int[5] { 4, 5, 7, 8, 3 };
        Pen[] penArrayExample = new Pen[3] { new Pen(Color.Red), new Pen(Color.Green), new Pen(Color.Blue) };

        Console.WriteLine(arrayExample[0]);
        Console.WriteLine(penArrayExample[0].Color);
    }

    public static void PopulateWithIndexes()
    {
        int[] numbers = new int[2];
        numbers[0] = 5;
        numbers[1] = 7;

        Console.WriteLine(numbers[0]);
        Console.WriteLine(numbers[1]);
    }

    public static void PrintWithFor()
    {
        int[] numbers = new int[5] { 4, 5, 7, 8, 3 };

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine(numbers[i]);
        }
    }

    public static void PrintWithForeach()
    {
        int[] numbers = new int[5] { 4, 5, 7, 8, 3 };

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }

    static void Main(string[] args)
    {
        DeclareAndAllocate();
        DeclareAllocateAndInitialize();
        PopulateWithIndexes();
        PrintWithFor();
        PrintWithForeach();
    }
}
