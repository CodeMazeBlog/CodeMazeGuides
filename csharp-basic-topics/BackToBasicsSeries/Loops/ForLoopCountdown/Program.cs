namespace ForLoopCountdown;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter number n that is greater than 1: ");
        int n = Convert.ToInt32(Console.ReadLine());

        for (int i = n; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
    }
}
