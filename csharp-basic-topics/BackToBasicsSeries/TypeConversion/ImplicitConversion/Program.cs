namespace ImplicitConversion;

class Program
{
    static void Main(string[] args)
    {
        double b = 12.45;
        int x = 10;

        b = b + x;

        Console.WriteLine(b); // 22.45
    }
}
