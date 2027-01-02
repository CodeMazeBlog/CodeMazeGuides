namespace FileAlreadyInUseException;

public static class FileOperations
{
    public static void ReadFile(string fileName)
    {
        File.Create(fileName);

        if (IsFileInUse(new FileInfo(fileName)))
        {
            Console.WriteLine("File is in use by another process.");
        }
        else
        {
            try
            {
                var fileContents = File.ReadAllText(fileName);
                Console.WriteLine("File contents: " + fileContents);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error reading the file: " + ex.Message);
            }
        }

        Console.ReadLine();
    }

    public static bool IsFileInUseGeneric(FileInfo file)
    {
        try
        {
            using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None);
        }
        catch (IOException)
        {
            return true;
        }

        return false;
    }

    public static bool IsFileInUse(FileInfo file)
    {
        try
        {
            using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None);
        }
        catch (IOException e) when (IsSharingViolation(e))
        {
            return true;
        }

        return false;
    }

    private static bool IsSharingViolation(IOException exception)
    {
        var errorCode = exception.HResult & 0x0000FFFF;

        if (OperatingSystem.IsWindows())
        {
            return errorCode == 32;
        }

        return errorCode == (OperatingSystem.IsMacOS() ? 35 : 11);
    }

    public static FileStream? TryOpenFile(string fileName)
    {
        try
        {
            return new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException e) when (IsSharingViolation(e))
        {
            return null;
        }
    }

    public static void WriteToFile(string fileName)
    {
        using var stream = TryOpenFile(fileName);

        if (stream is null)
        {
            Console.WriteLine("File is in use, try again later.");

            return;
        }

        stream.Seek(0, SeekOrigin.End);

        using var writer = new StreamWriter(stream);
        writer.WriteLine("Hello from Code Maze");
    }
}
