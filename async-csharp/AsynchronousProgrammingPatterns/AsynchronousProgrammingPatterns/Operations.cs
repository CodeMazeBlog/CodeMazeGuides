namespace AsynchronousProgrammingPatterns;

public class Operations
{
    public Task<int> OperationName1Async(int param)
    {
        // more code
        return Task.FromResult(1);
    }

    public async Task<int> OperationName2Async(int param)
    {
        // more code with await
        return 1;
    }
}
