namespace ListExamples;

class Program
{
    public static void CreateLists()
    {
        List<int> numberList = new List<int>();
        List<Student> students = new List<Student>();

        Console.WriteLine(numberList.Count);
        Console.WriteLine(students.Count);

        List<int> listWithCapacity = new List<int>(2);
        Console.WriteLine(listWithCapacity.Count);

        int[] nums = new int[5] { 1, 2, 3, 4, 5 };
        List<int> numbers = new List<int>(nums);
        Console.WriteLine(numbers.Count);

        int number = numbers[1];
        Console.WriteLine(number);
    }

    public static void UseListMethods()
    {
        List<int> numbers = new List<int>();
        numbers.Add(34);
        numbers.Add(58);
        numbers.Add(69);

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine();

        int[] nums = new int[] { 1, 22, 44 };
        numbers.AddRange(nums);

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine();

        if (numbers.Contains(34))
        {
            Console.WriteLine("The number 34 exists in a list");
        }

        int index = numbers.IndexOf(58);
        if (index != -1)
        {
            Console.WriteLine($"The number 58 is on the index: {index}");
        }
        Console.WriteLine();

        int[] copyArray = new int[6];
        numbers.CopyTo(copyArray);

        foreach (int copyNumber in copyArray)
        {
            Console.WriteLine(copyNumber);
        }
        Console.WriteLine();

        numbers.Remove(69);
        Console.WriteLine(numbers.Count);

        numbers.Clear();
        Console.WriteLine(numbers.Count);
    }

    static void Main(string[] args)
    {
        CreateLists();
        UseListMethods();
    }
}
