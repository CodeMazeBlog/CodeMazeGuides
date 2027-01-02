using System.Text;

namespace AsynchronousProgrammingPatterns.Providers;

public class ApmFileReader
{
    private const int InputReportLength = 1024;
    private FileStream? _fileStream;

    public void BeginReadAsync()
    {
        var buffer = new byte[InputReportLength];
        _fileStream = new FileStream("user.txt",
            new FileStreamOptions { Options = FileOptions.Asynchronous });

        _fileStream.BeginRead(buffer, 0, InputReportLength, ReadCallbackAsync, buffer);
    }

    private void ReadCallbackAsync(IAsyncResult iResult)
    {
        var bytesRead = _fileStream!.EndRead(iResult);
        _fileStream.Dispose();

        var buffer = (byte[])iResult.AsyncState!;
        Console.WriteLine(Encoding.UTF8.GetString(buffer, 0, bytesRead));
    }
}
