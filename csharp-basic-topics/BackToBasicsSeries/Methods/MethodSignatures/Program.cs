namespace MethodSignatures;

class Program
{
    public static int GetValue(int number)
    {
        return number + 3;
    }

    public static double GetValue(double number)
    {
        return number + 3;
    }

    private static void WriteName(string name)
    {
        Console.WriteLine(name);
    }

    static void Main(string[] args)
    {
        int result = GetValue(5);
        Console.WriteLine(result);

        WriteName("John");

        Console.WriteLine(GetValue(2.5));
    }
}
