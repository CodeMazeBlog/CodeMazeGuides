namespace ExplicitConversion;

class Program
{
    static void Main(string[] args)
    {
        int a;
        double b = 10.7;

        a = (int)b;

        Console.WriteLine(a); // 10
    }
}
