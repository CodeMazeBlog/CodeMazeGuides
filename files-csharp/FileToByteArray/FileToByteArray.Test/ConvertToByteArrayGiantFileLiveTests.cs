namespace FileToByteArray.Test;

// Note: Running these tests will generate a temporary file of size ~ 2 GB
// The file will be cleaned up after the tests run
public class ConvertToByteArrayGiantFileLiveTests(LiveTestGiantFileFixture fixture)
    : IClassFixture<LiveTestGiantFileFixture>
{
    [Fact]
    public void GivenGiantFileWithLengthExceedingMaxArray_WhenConvertingUsingReadAllBytes_ThenThrowsIOException()
    {
        Assert.Throws<IOException>(() => _ = File.ReadAllBytes(fixture.GiantTestFile));
    }

    [Fact]
    public async Task
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertingUsingReadAllBytesAsync_ThenThrowsIOException()
    {
        await Assert.ThrowsAsync<IOException>(async () => _ = await File.ReadAllBytesAsync(fixture.GiantTestFile));
    }

    [Fact]
    public void
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertUsingPooledArray_ThenThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var (array, _) = ToByteArrayMethods.ConvertToPooledArray(fixture.GiantTestFile);
            ArrayPool<byte>.Shared.Return(array);
        });
    }

    [Fact]
    public async Task
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertUsingMemoryStreamAsync_ThenThrowsArgumentOutOfRangeException()
    {
        var ex = await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
            _ = await ToByteArrayMethods.ConvertUsingMemoryStreamAsync(fixture.GiantTestFile);
        });

        Assert.True(ex is OutOfMemoryException or IOException);
    }

    [Fact]
    public void
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertUsingPooledWriter_ThenThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = ToByteArrayMethods.ConvertUsingPooledWriter(fixture.GiantTestFile);
        });
    }

    [Fact]
    public async Task
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertUsingPooledWriterAsync_ThenThrowsArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
        {
            _ = await ToByteArrayMethods.ConvertUsingPooledWriterAsync(fixture.GiantTestFile);
        });
    }

    [Fact]
    public void
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertUsingMemoryStream_ThenThrowsException()
    {
        var ex = Assert.ThrowsAny<Exception>(() =>
        {
            _ = ToByteArrayMethods.ConvertUsingMemoryStream(fixture.GiantTestFile);
        });

        Assert.True(ex is OutOfMemoryException or IOException);
    }

    [Fact]
    public async Task
        GivenGiantFileWithLengthExceedingMaxArray_WhenConvertUsingPooledArrayAsync_ThenThrowsArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
        {
            var (array, _) = await ToByteArrayMethods.ConvertToPooledArrayAsync(fixture.GiantTestFile);
            ArrayPool<byte>.Shared.Return(array);
        });
    }

    [Fact]
    public async Task GivenGiantFile_WhenCallingConvertInChunksMemoryMapped_ThenReturnsCorrectContent()
    {
        using var md5Hasher = MD5.Create();
        await foreach (var chunk in ToByteArrayMethods.ConvertInChunksMemoryMapped(fixture.GiantTestFile,
            ToByteArrayMethods.DefaultBufferSize))
        {
            md5Hasher.TransformBlock(chunk, 0,
                chunk.Length, null, 0);
        }

        md5Hasher.TransformFinalBlock([], 0, 0);

        Assert.Equal(fixture.GiantTestFileHash, md5Hasher.Hash);
    }

    [Fact]
    public async Task GivenGiantFile_WhenCallingConvertInChunksFileStream_ThenReturnsCorrectContent()
    {
        using var md5Hasher = MD5.Create();
        await foreach (var chunk in ToByteArrayMethods.ConvertInChunksFileStream(fixture.GiantTestFile,
            ToByteArrayMethods.DefaultBufferSize))
        {
            md5Hasher.TransformBlock(chunk, 0,
                chunk.Length, null, 0);
        }

        md5Hasher.TransformFinalBlock([], 0, 0);

        Assert.Equal(fixture.GiantTestFileHash, md5Hasher.Hash);
    }
}