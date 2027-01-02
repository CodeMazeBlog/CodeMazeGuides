namespace FileMethods;

class Program
{
    public static void WriteAllText()
    {
        string path = Path.Combine("FileExamples", "test.txt");
        string content = "Example content as a string message";

        File.WriteAllText(path, content);

        Console.WriteLine($"The file exists: {File.Exists(path)}");
    }

    public static void WriteAllLines()
    {
        string path = Path.Combine("FileExamples", "WriteAllLines.txt");
        string[] contentArray = new string[3] { "Example content as a string message", "Another string text", "The last string" };

        File.WriteAllLines(path, contentArray);
    }

    public static void ReadAllText()
    {
        string path = Path.Combine("FileExamples", "WriteAllLines.txt");

        string readAllText = File.ReadAllText(path);

        Console.WriteLine(readAllText);
    }

    public static void ReadAllLines()
    {
        string path = Path.Combine("FileExamples", "WriteAllLines.txt");

        string[] readAllLines = File.ReadAllLines(path);

        foreach (string line in readAllLines)
        {
            Console.WriteLine(line);
        }
    }

    public static void Delete()
    {
        string path = Path.Combine("FileExamples", "WriteAllLines.txt");

        File.Delete(path);

        Console.WriteLine($"The file exists: {File.Exists(path)}");
    }

    public static void Move()
    {
        string path = Path.Combine("FileExamples", "test.txt");
        string moveToPath = Path.Combine("FileMoveExamples", "MovedFile.txt");

        if (File.Exists(moveToPath)) //if the file on the target location exists, we need to remove it first.
        {
            File.Delete(moveToPath);
        }

        File.Move(path, moveToPath);

        Console.WriteLine($"The old file exists: {File.Exists(path)}");
        Console.WriteLine($"The moved file exists: {File.Exists(moveToPath)}");
    }

    public static void AppendAllText()
    {
        string path = Path.Combine("FileExamples", "test.txt");
        string content = "Append this content as a string message" + Environment.NewLine;

        File.AppendAllText(path, content);

        Console.Write(File.ReadAllText(path));
    }

    public static void AppendAllLines()
    {
        string path = Path.Combine("FileExamples", "test.txt");
        string[] content = new string[2] { "Append this content as a string message", "Another text line" };

        File.AppendAllLines(path, content);

        Console.Write(File.ReadAllText(path));
    }

    static void Main(string[] args)
    {
        Directory.CreateDirectory("FileExamples");
        Directory.CreateDirectory("FileMoveExamples");

        WriteAllText();
        WriteAllLines();
        ReadAllText();
        ReadAllLines();
        Delete();
        Move();
        AppendAllText();
        AppendAllLines();
    }
}
