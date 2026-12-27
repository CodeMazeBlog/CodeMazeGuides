namespace CountDivisions;

class Program
{
    public static int CountDivisions(double number)
    {
        int count = 0;

        if (number != 0 && number % 2 == 0)
        {
            count++;
            number /= 2;
            return count += CountDivisions(number);
        }

        return count;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Enter your number: ");
        double number = Convert.ToDouble(Console.ReadLine());

        int count = CountDivisions(number);

        Console.WriteLine($"Total number of divisions: {count}");
    }
}
