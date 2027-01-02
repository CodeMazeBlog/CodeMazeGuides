namespace OptionalParameters;

class Program
{
    public static void MethodWithOptParams(int first, int second = 10)
    {
        Console.WriteLine(first + second);
    }

    static void Main(string[] args)
    {
        MethodWithOptParams(20);
        MethodWithOptParams(20, 35);
    }
}
