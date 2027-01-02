namespace NestedConditions;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number > 50)
        {
            if (number % 2 == 0) // an even number divided by two always has the remainder zero
            {
                Console.WriteLine(number * 2);
            }
            else
            {
                Console.WriteLine(number * 3);
            }
        }
        else
        {
            Console.WriteLine(number * 5);
        }
    }
}
