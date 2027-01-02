namespace NullableTypes;

class Program
{
    static void Main(string[] args)
    {
        int? number = null;
        int another = 200;

        number = 345;
        number = another;
        Console.WriteLine(number);

        number = null;
        another = number ?? 0;
        Console.WriteLine(another);

        number = 234; //comment this line to print out the result from the else block

        if (number.HasValue)
        {
            Console.WriteLine(number.Value);
        }
        else
        {
            Console.WriteLine("number is null");
        }
    }
}
