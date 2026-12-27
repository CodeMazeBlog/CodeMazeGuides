namespace Tests;

// Every test gets its own new, empty folder as the current directory.
public class StreamWriterAndStreamReaderTests : IDisposable
{
    private readonly string _originalDirectory = Directory.GetCurrentDirectory();

    public StreamWriterAndStreamReaderTests()
        => Directory.SetCurrentDirectory(Directory.CreateTempSubdirectory("streams-").FullName);

    public void Dispose() => Directory.SetCurrentDirectory(_originalDirectory);

    [Fact]
    public void ReaderMethodsPrintTheSameFileInFourWays()
    {
        var lines = ConsoleRunner.Run("ReaderMethods");

        Assert.Equal(
            [
                "The first character as a number: 70", "First line", "Second line",
                "First line", "Second line",
                "First line", "Second line", "Characters left to read: 0",
                "First line", "Second line"
            ], lines);
    }

    [Fact]
    public void ReaderMethodsCloseTheFile()
    {
        ConsoleRunner.Run("ReaderMethods");

        // Opening a file with FileShare.None fails while a reader or a writer still uses it.
        using var file = new FileStream("test.txt", FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        Assert.True(file.Length > 0);
    }

    [Theory]
    [InlineData("RandomNumbersFile")]
    [InlineData("RandomNumbersFileWithUsing")]
    public void FiveNumbersAreWrittenAndTheLargestIsPrinted(string project)
    {
        var lines = ConsoleRunner.Run(project);

        var numbers = File.ReadAllLines("numbers.txt").Select(int.Parse).ToArray();
        Assert.Equal(5, numbers.Length);
        Assert.All(numbers, number => Assert.InRange(number, 1, 100));
        Assert.Equal([.. numbers.Select(number => number.ToString()), $"Max number is: {numbers.Max()}"], lines);
    }

    [Theory]
    [InlineData("RandomNumbersFile")]
    [InlineData("RandomNumbersFileWithUsing")]
    public void TheSecondRunOverwritesTheFile(string project)
    {
        ConsoleRunner.Run(project);
        ConsoleRunner.Run(project);

        Assert.Equal(5, File.ReadAllLines("numbers.txt").Length);
    }
}
