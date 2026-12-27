namespace ExplicitImplementation;

public class ExampleClass: Interface1, Interface2
{
    void Interface1.MethodExample()
    {
        Console.WriteLine("MethodExample from Interface1.");
    }

    void Interface2.MethodExample()
    {
        Console.WriteLine("MethodExample from Interface2.");
    }
}
