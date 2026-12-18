namespace HowToConvertReadOnlyMemoryToByteArrayInCSharpUnitTests;

public class ProgramTests
{
    private const string FooHash =
        "3F-AE-AF-C2-8D-3C-31-E6-D7-BF-62-8A-53-43-8E-7D-24-A8-68-16-F1-5D-10-F6-BA-54-E1-8F-8F-EC-26-C2";

    [Fact]
    public void GivenReadOnlyMemoryOfBytes_WhenToArray_ThenReturnsIndependentCopy()
    {
        // Arrange
        byte[] source = [1, 2, 3, 4, 5];
        ReadOnlyMemory<byte> memory = source;

        // Act
        var copy = memory.ToArray();
        source[0] = 99;

        // Assert
        Assert.NotSame(source, copy);
        Assert.Equal("01-02-03-04-05", BitConverter.ToString(copy));
    }

    [Fact]
    public void GivenWholeArray_WhenGetArrayOrCopy_ThenReturnsSameArray()
    {
        // Arrange
        byte[] buffer = [1, 2, 3, 4, 5];

        // Act
        var result = MemoryConversions.GetArrayOrCopy(buffer);

        // Assert
        Assert.Same(buffer, result);
    }

    [Fact]
    public void GivenSlice_WhenGetArrayOrCopy_ThenReturnsCopyOfSlice()
    {
        // Arrange
        byte[] buffer = [1, 2, 3, 4, 5];

        // Act
        var result = MemoryConversions.GetArrayOrCopy(buffer.AsMemory(1, 3));

        // Assert
        Assert.NotSame(buffer, result);
        Assert.Equal("02-03-04", BitConverter.ToString(result));
    }

    [Fact]
    public void GivenReadOnlyMemoryToByteArray_WhenInputIsValidIntArray123_ThenReturnsByteArray()
    {
        // Arrange
        var expected = "01-00-00-00-02-00-00-00-03-00-00-00";
        var input = new[] { 1, 2, 3 };

        // Act
        var result = MemoryConversions.ReadOnlyMemoryToByteArray<int>(input);

        // Assert
        Assert.Equal(expected, BitConverter.ToString(result));
    }

    [Fact]
    public void GivenReadOnlyMemoryToByteArray_WhenInputIsValidStringFoo_ThenReturnsByteArray()
    {
        // Arrange
        var expected = "66-00-6F-00-6F-00";
        var input = "foo";

        // Act
        var result = MemoryConversions.ReadOnlyMemoryToByteArray(input.AsMemory());

        // Assert
        Assert.Equal(expected, BitConverter.ToString(result));
    }

    [Fact]
    public void GivenStructWithReference_WhenReadOnlyMemoryToByteArray_ThenThrowsArgumentException()
    {
        // Arrange
        var input = new[] { new Named("foo") };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => MemoryConversions.ReadOnlyMemoryToByteArray<Named>(input));
    }

    [Fact]
    public void GivenSaveText_WhenInputIsFoo_ThenSavesFileAndReturnsHash()
    {
        // Arrange
        var path = Path.GetTempFileName();

        // Act
        var result = MemoryConversions.SaveText(path, "foo".AsMemory());

        // Assert
        Assert.Equal(FooHash, BitConverter.ToString(result));
        Assert.Equal(6, new FileInfo(path).Length);

        // Cleanup
        File.Delete(path);
    }

    [Fact]
    public void GivenSaveTextWithoutCopy_WhenInputIsFoo_ThenSavesFileAndReturnsSameHash()
    {
        // Arrange
        var path = Path.GetTempFileName();

        // Act
        var result = MemoryConversions.SaveTextWithoutCopy(path, "foo".AsMemory());

        // Assert
        Assert.Equal(FooHash, BitConverter.ToString(result));
        Assert.Equal(6, new FileInfo(path).Length);

        // Cleanup
        File.Delete(path);
    }

    private readonly record struct Named(string Name);
}
