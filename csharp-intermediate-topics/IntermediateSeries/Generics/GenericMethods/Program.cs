namespace GenericMethods;

class Program
{
    public static void ExampleMethod<T>(T param1, T param2)
    {
        Console.WriteLine($"{param1} and {param2}");
    }

    static void Main(string[] args)
    {
        ExampleMethod<int>(5, 8);
        ExampleMethod<string>("John", "Jane");
        ExampleMethod(12, 74);
    }
}
