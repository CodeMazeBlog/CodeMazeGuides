namespace PrefixAndSuffixIncrement;

class Program
{
    static void Main(string[] args)
    {
        int a = 15;
        int b = ++a;

        int c = 20;
        int d = c++;

        Console.WriteLine(a); // 16
        Console.WriteLine(b); // 16
        Console.WriteLine(c); // 21
        Console.WriteLine(d); // 20
    }
}
