namespace FuncAndAction;

class Program
{
    public static int Sum(int a, int b)
    {
        return a + b;
    }

    public static void Write(string text)
    {
        Console.WriteLine(text);
    }

    static void Main(string[] args)
    {
        Func<int, int, int> sumDelegate = Sum;
        Console.WriteLine(sumDelegate(10, 20));

        Func<int, int, int> subtractDelegate = (a, b) => a - b;
        Console.WriteLine(subtractDelegate(10, 20));

        Action<string> writeDelegate = Write;
        writeDelegate("String parameter to write.");
    }
}
