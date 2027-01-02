namespace AbstractClassExample;

public abstract class FileBase: IWriter
{
    public void WriteFile()
    {
        Console.WriteLine("Writing file in the FileBase class.");
    }

    public abstract void FormatFile();
}
