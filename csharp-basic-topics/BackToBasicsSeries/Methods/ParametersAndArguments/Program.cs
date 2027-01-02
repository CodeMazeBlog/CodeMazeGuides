namespace ParametersAndArguments;

class Program
{
    public static void WriteAllNumbers(int a, int b, int c)
    {
        Console.WriteLine($"{a} {b} {c}");
    }

    static void Main(string[] args)
    {
        WriteAllNumbers(15, 16, 67);
    }
}
