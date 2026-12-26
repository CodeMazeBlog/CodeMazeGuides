namespace GetNumberOfLinesInTextFile;

public class FileHelper
{
    public static int CountLinesUsingReadAllLinesMethod(string fileName)
    {
        if (!File.Exists(fileName))
        {
            throw new FileNotFoundException($"File not found: {fileName}");
        }

        var numberOfLines = File.ReadAllLines(fileName).Length;

        return numberOfLines;
    }

    public static int CountLinesUsingStreamReader(string fileName)
    {
        if (!File.Exists(fileName))
        {
            throw new FileNotFoundException($"File not found: {fileName}");
        }

        var lineCount = 0;
        using StreamReader reader = new(fileName);

        while (reader.ReadLine() is not null)
        {
            lineCount++;
        }

        return lineCount;
    }

    public static int CountLinesUsingReadLinesMethod(string fileName)
    {
        if (!File.Exists(fileName))
        {
            throw new FileNotFoundException($"File not found: {fileName}");
        }

        IEnumerable<string> lines = File.ReadLines(fileName);

        return lines.Count();
    }

    public static int CountNonBlankLines(string fileName)
    {
        return File.ReadLines(fileName).Count(line => !string.IsNullOrWhiteSpace(line));
    }

    public static long CountLinesUsingBuffer(string fileName)
    {
        using StreamReader reader = new(fileName);

        var buffer = new char[4096];
        var lastCharacter = '\n';
        var lineCount = 0L;
        int charactersRead;

        while ((charactersRead = reader.Read(buffer)) > 0)
        {
            lineCount += buffer.AsSpan(0, charactersRead).Count('\n');
            lastCharacter = buffer[charactersRead - 1];
        }

        return lastCharacter == '\n' ? lineCount : lineCount + 1;
    }
}
