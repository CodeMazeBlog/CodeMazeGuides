using ConcurrentStackInCSharp;

namespace Tests;

public class BasicOperationsTests
{
    [Fact]
    public void When_BasicOperationsRun_Then_OutputMatchesTheArticle()
    {
        // Arrange
        string[] expectedLines =
        [
            "4 3 2 1 ",
            "Peek Succeeded",
            "Value of topItem: 4",
            "Popped Item : 4",
            "Number of items popped: 3",
            "Popped Items : 5 4 3",
            "Processing 3",
            "Processing 3",
            "Processing 2",
            "Processing 1",
            "Is empty: True"
        ];
        var originalOutput = Console.Out;
        using var output = new StringWriter();

        // Act
        try
        {
            Console.SetOut(output);
            BasicOperations.Run();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        // Assert
        Assert.Equal(expectedLines, output.ToString().TrimEnd('\r', '\n').ReplaceLineEndings("\n").Split('\n'));
    }
}
