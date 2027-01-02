namespace ConvertClass;

class Program
{
    static void Main(string[] args)
    {
        int a = 15;
        // string s = a; // this is not allowed

        string s1 = Convert.ToString(a);
        // or
        string s2 = a.ToString();
        Console.WriteLine(s1); // 15
        Console.WriteLine(s2); // 15

        int number = Convert.ToInt32("15");
        Console.WriteLine(number + 1); // 16

        double b = 10.7;
        Console.WriteLine((int)b); // 10
        Console.WriteLine(Convert.ToInt32(b)); // 11
    }
}
