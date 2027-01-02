namespace ExplicitImplementation;

class Program
{
    static void Main(string[] args)
    {
        ExampleClass example = new ExampleClass();

        Interface1 first = example;
        first.MethodExample();

        Interface2 second = example;
        second.MethodExample();
    }
}
