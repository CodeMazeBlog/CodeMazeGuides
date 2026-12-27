namespace OperationsWithDelegates;

public class ExecutionManager
{
    public Dictionary<Operation, Func<int>> FuncExecute { get; set; }

    public ExecutionManager(Func<int> sum, Func<int> subtract, Func<int> multiply)
    {
        FuncExecute = new Dictionary<Operation, Func<int>>(3);

        FuncExecute.Add(Operation.Sum, sum);
        FuncExecute.Add(Operation.Subtract, subtract);
        FuncExecute.Add(Operation.Multiply, multiply);
    }
}
