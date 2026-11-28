using App;
using Moq;

namespace Tests;

public class MemoryUseCasesTest
{
    private readonly Mock<TextWriter> _mockTextWriter;

    public MemoryUseCasesTest()
    {
        _mockTextWriter = new Mock<TextWriter>();
        Console.SetOut(_mockTextWriter.Object);
    }

    [Fact]
    public void WhenCreateMemoryFromArrayCalled_ThenShouldWriteTheLength()
    {
        MemoryUseCases.CreateMemoryFromArray();

        _mockTextWriter.Verify(tw => tw.WriteLine(10), Times.Once);
    }

    [Fact]
    public void WhenStackDataNeedsAnArrayCalled_ThenShouldWriteSixValues()
    {
        MemoryUseCases.StackDataNeedsAnArray();

        _mockTextWriter.Verify(tw => tw.WriteLine(It.IsAny<int>()), Times.Exactly(6));
    }

    [Fact]
    public async Task WhenProcessMemoryAsyncCalled_ThenShouldWriteEveryValue()
    {
        await MemoryUseCases.ProcessMemoryAsync(new[] { 1, 2, 3 });

        _mockTextWriter.Verify(tw => tw.WriteLine(It.IsAny<int>()), Times.Exactly(3));
    }

    [Fact]
    public void WhenStringAsMemoryExtensionMethodCalled_ThenShouldWriteCodeMaze()
    {
        MemoryUseCases.StringAsMemoryExtensionMethod();

        _mockTextWriter.Verify(tw => tw.WriteLine("Code Maze"), Times.Once);
    }

    [Fact]
    public void WhenUseMemoryOwnerCalled_ThenShouldWriteOnlyTheRequestedTenValues()
    {
        MemoryUseCases.UseMemoryOwner();

        _mockTextWriter.Verify(tw => tw.WriteLine(It.IsAny<int>()), Times.Exactly(10));
    }

    [Fact]
    public async Task WhenProcessFileAsyncCalled_ThenShouldWriteEveryCharacter()
    {
        var filePath = "test.txt";
        var fileContent = "Hello World";
        await File.WriteAllTextAsync(filePath, fileContent);
        await MemoryUseCases.ProcessFileAsync(filePath);

        _mockTextWriter.Verify(tw => tw.Write(It.IsAny<char>()), Times.Exactly(fileContent.Length));
        File.Delete(filePath);
    }
}
