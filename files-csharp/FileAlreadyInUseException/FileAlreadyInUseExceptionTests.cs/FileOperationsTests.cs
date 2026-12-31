using FileAlreadyInUseException;
using Xunit;

namespace FileAlreadyInUseExceptionTests;

public class FileOperationsTests
{
    [Fact]
    public void WhenFileNotInUse_AndIsFileInUseGeneric_ThenReturnsFalse()
    {
        // Arrange
        var filePath = "testFile0.txt";
        File.Create(filePath).Dispose();

        // Act
        var result = FileOperations.IsFileInUseGeneric(new FileInfo(filePath));

        // Assert
        File.Delete(filePath);
        Assert.False(result);
    }

    [Fact]
    public void WhenFileInUse_AndIsFileInUseGeneric_ThenReturnsTrue()
    {
        // Arrange
        var filePath = "testFile1.txt";
        var fileStream = File.Create(filePath);

        // Act
        var result = FileOperations.IsFileInUseGeneric(new FileInfo(filePath));

        // Assert
        fileStream.Close();
        File.Delete(filePath);
        Assert.True(result);
    }

    [Fact]
    public void WhenFileNotInUse_AndIsFileInUse_ThenReturnsFalse()
    {
        // Arrange
        var filePath = "testFile2.txt";
        File.Create(filePath).Dispose();

        // Act
        var result = FileOperations.IsFileInUse(new FileInfo(filePath));

        // Assert
        File.Delete(filePath);
        Assert.False(result);
    }

    [Fact]
    public void WhenFileInUse_AndIsFileInUse_ThenReturnsTrue()
    {
        // Arrange
        var filePath = "testFile3.txt";
        var fileStream = File.Create(filePath);

        // Act
        var result = FileOperations.IsFileInUse(new FileInfo(filePath));

        // Assert
        fileStream.Close();
        File.Delete(filePath);
        Assert.True(result);
    }

    [Fact]
    public void WhenFileDoesNotExist_ThenOnlyTheGenericCheckReturnsTrue()
    {
        // Arrange
        var file = new FileInfo("missingFile.txt");

        // Act
        var genericResult = FileOperations.IsFileInUseGeneric(file);

        // Assert
        Assert.True(genericResult);
        Assert.Throws<FileNotFoundException>(() => FileOperations.IsFileInUse(file));
    }

    [Fact]
    public void WhenFileInUse_AndTryOpenFile_ThenReturnsNull()
    {
        // Arrange
        var filePath = "testFile4.txt";
        var fileStream = File.Create(filePath);

        // Act
        using var result = FileOperations.TryOpenFile(filePath);

        // Assert
        fileStream.Close();
        File.Delete(filePath);
        Assert.Null(result);
    }

    [Fact]
    public void WhenFileNotInUse_AndWriteToFile_ThenTextIsWritten()
    {
        // Arrange
        var filePath = "testFile5.txt";
        File.Create(filePath).Dispose();

        // Act
        FileOperations.WriteToFile(filePath);
        var contents = File.ReadAllText(filePath);

        // Assert
        File.Delete(filePath);
        Assert.Equal("Hello from Code Maze" + Environment.NewLine, contents);
    }
}
