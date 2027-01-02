namespace ClassAgainstStructure;

class Program
{
    static void Main(string[] args)
    {
        Test test = new Test(10);
        Console.WriteLine(test.Number);

        ChangeNumber(test);
        Console.WriteLine(test.Number);

        TestStructure testStructure = new TestStructure(10);
        Console.WriteLine(testStructure.Number);

        ChangeNumber(testStructure);
        Console.WriteLine(testStructure.Number);
    }

    public static void ChangeNumber(Test test)
    {
        test.Number = 45;
    }

    public static void ChangeNumber(TestStructure testStructure)
    {
        testStructure.Number = 45;
    }
}
