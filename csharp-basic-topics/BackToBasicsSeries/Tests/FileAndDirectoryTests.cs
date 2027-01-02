namespace Tests;

// Every test gets its own new, empty folder as the current directory.
public class FileAndDirectoryTests : IDisposable
{
    private static readonly string[] FileMethodsOutput =
    [
        "The file exists: True",
        "Example content as a string message", "Another string text", "The last string", "",
        "Example content as a string message", "Another string text", "The last string",
        "The file exists: False",
        "The old file exists: False", "The moved file exists: True",
        "Append this content as a string message",
        "Append this content as a string message", "Append this content as a string message", "Another text line"
    ];

    private readonly string _originalDirectory = Directory.GetCurrentDirectory();

    public FileAndDirectoryTests()
        => Directory.SetCurrentDirectory(Directory.CreateTempSubdirectory("files-").FullName);

    public void Dispose() => Directory.SetCurrentDirectory(_originalDirectory);

    [Fact]
    public void FileMethodsPrintTheResultOfEveryMethod()
        => Assert.Equal(FileMethodsOutput, ConsoleRunner.Run("FileMethods"));

    [Fact]
    public void FileMethodsLeaveTheAppendedFileAndTheMovedFile()
    {
        ConsoleRunner.Run("FileMethods");

        Assert.Equal("Example content as a string message", File.ReadAllText(Path.Combine("FileMoveExamples", "MovedFile.txt")));
        Assert.Equal(3, File.ReadAllLines(Path.Combine("FileExamples", "test.txt")).Length);
        Assert.Single(Directory.GetFiles("FileExamples"));
        Assert.Single(Directory.GetFiles("FileMoveExamples"));
    }

    [Fact]
    public void FileMethodsGiveTheSameResultInTheSecondRun()
    {
        ConsoleRunner.Run("FileMethods");

        Assert.Equal(FileMethodsOutput, ConsoleRunner.Run("FileMethods"));
    }

    [Fact]
    public void DirectoryMethodsPrintTheResultOfEveryMethod()
    {
        var parent = Path.Combine(Directory.GetCurrentDirectory(), "DirectoryExample", "SubDir1");

        var lines = ConsoleRunner.Run("DirectoryMethods");

        Assert.Equal(
            [
                $"Full name: {Path.Combine(parent, "SubDir2")}, Name: SubDir2, Parent: {parent}",
                "The directory exists: False",
                "The old directory exists: False", "The subdirectory moved too: True",
                "The directory exists: False"
            ], lines);
    }

    [Fact]
    public void DirectoryMethodsLeaveNothingBehindAndCanRunAgain()
    {
        ConsoleRunner.Run("DirectoryMethods");
        ConsoleRunner.Run("DirectoryMethods");

        Assert.Empty(Directory.GetFileSystemEntries("."));
    }
}
