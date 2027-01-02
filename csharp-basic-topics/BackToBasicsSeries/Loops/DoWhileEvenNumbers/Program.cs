namespace DoWhileEvenNumbers;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the upper border number n: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int sum = 0;
        int startingNumber = 0;

        do
        {
            sum += startingNumber;
            startingNumber += 2;
        } while (startingNumber <= n);

        Console.WriteLine($"Sum of all the even numbers to n is {sum}");
    }
}
