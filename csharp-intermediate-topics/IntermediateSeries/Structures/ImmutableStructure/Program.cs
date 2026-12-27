namespace ImmutableStructure;

class Program
{
    static void Main(string[] args)
    {
        TestStructure testStructure = new TestStructure(10);
        Console.WriteLine(testStructure.Number);

        testStructure = new TestStructure(45);
        Console.WriteLine(testStructure.Number);
    }
}
