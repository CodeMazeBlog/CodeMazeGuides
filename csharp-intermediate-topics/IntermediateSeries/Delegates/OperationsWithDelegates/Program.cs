namespace OperationsWithDelegates;

class Program
{
    static void Main(string[] args)
    {
        var opManager = new OperationManager(20, 10);

        var result = opManager.Execute(Operation.Sum);
        Console.WriteLine($"The result of the operation is {result}");

        result = opManager.Execute(Operation.Subtract);
        Console.WriteLine($"The result of the operation is {result}");

        result = opManager.Execute(Operation.Multiply);
        Console.WriteLine($"The result of the operation is {result}");
    }
}
