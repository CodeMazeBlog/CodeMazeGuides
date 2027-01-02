namespace RunCodeInNewThreadConsoleApplication;

public class PdfValidator
{
    private readonly int _instanceNumber;

    public PdfValidator(int instanceNumber)
    {
        _instanceNumber = instanceNumber;
    }

    internal int Delay { get; set; } = Random.Shared.Next(1, 5);

    public string ValidateFile()
    {
        Console.WriteLine($"{ThreadInfo.Log()} PDF Validation {_instanceNumber} starting.");

        //let's pretend this is a long, CPU-intensive work.
        Thread.Sleep(TimeSpan.FromSeconds(Delay));

        Console.WriteLine($"{ThreadInfo.Log()} PDF Validation {_instanceNumber} finishing after {Delay}s.");

        //let's get some random dummy result
        return $"File {_instanceNumber} valid: [{Random.Shared.Next(0, 2) == 1}]";
    }
}
