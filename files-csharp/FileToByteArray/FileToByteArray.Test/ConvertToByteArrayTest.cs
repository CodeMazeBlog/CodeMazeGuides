namespace FileToByteArray.Test;

public sealed class ConvertToByteArrayTest(TestFilesFixture fixture) : IClassFixture<TestFilesFixture>
{
    [Fact]
    public void GivenFile_WhenConvertingUsingReadAllBytes_ThenReturnsCorrectContent()
    {
        var bytes = File.ReadAllBytes(fixture.SmallTestFile);

        Assert.Equal(fixture.SmallTestFileExpectedBytes, bytes);
    }

    [Fact]
    public async Task GivenFile_WhenConvertingUsingReadAllBytesAsync_ThenReturnsCorrectContent()
    {
        var bytes = await File.ReadAllBytesAsync(fixture.SmallTestFile);

        Assert.Equal(fixture.SmallTestFileExpectedBytes, bytes);
    }

    [Fact]
    public void GivenFile_WhenConvertUsingMemoryStream_ThenReturnsCorrectContent()
    {
        var bytes = ToByteArrayMethods.ConvertUsingMemoryStream(fixture.SmallTestFile);

        Assert.Equal(fixture.SmallTestFileExpectedBytes, bytes);
    }

    [Fact]
    public async Task GivenFile_WhenConvertUsingMemoryStreamAsync_ThenReturnsCorrectContent()
    {
        var bytes = await ToByteArrayMethods.ConvertUsingMemoryStreamAsync(fixture.SmallTestFile);

        Assert.Equal(fixture.SmallTestFileExpectedBytes, bytes);
    }

    [Fact]
    public void GivenLargeFileExceedingBufferSize_WhenConvertUsingMemoryStream_ThenReturnsCorrectContent()
    {
        var bytes = ToByteArrayMethods.ConvertUsingMemoryStream(fixture.LargeTestFile);

        Assert.Equal(fixture.LargeTestFileExpectedBytes, bytes);
    }

    [Fact]
    public async Task GivenLargeFileExceedingBufferSize_WhenConvertUsingMemoryStreamAsync_ThenReturnsCorrectContent()
    {
        var bytes = await ToByteArrayMethods.ConvertUsingMemoryStreamAsync(fixture.LargeTestFile);

        Assert.Equal(fixture.LargeTestFileExpectedBytes, bytes);
    }


    [Fact]
    public void
        GivenLargeFileExceedingBufferSize_WhenConvertingUsingPooledArray_ThenReturnsCorrectContent()
    {
        byte[]? rentedArray = null;
        try
        {
            (rentedArray, var length) = ToByteArrayMethods.ConvertToPooledArray(fixture.LargeTestFile);

            Assert.Equal(fixture.LargeTestFileExpectedBytes, rentedArray.AsSpan(0, length).ToArray());
        }
        finally
        {
            if (rentedArray is not null)
            {
                ArrayPool<byte>.Shared.Return(rentedArray);
            }
        }
    }

    [Fact]
    public async Task
        GivenLargeFileExceedingBufferSize_WhenConvertingUsingPooledArrayAsync_ThenReturnsCorrectContent()
    {
        byte[]? rentedArray = null;
        try
        {
            (rentedArray, var length) = await ToByteArrayMethods.ConvertToPooledArrayAsync(fixture.LargeTestFile);

            Assert.Equal(fixture.LargeTestFileExpectedBytes, rentedArray.AsSpan(0, length).ToArray());
        }
        finally
        {
            if (rentedArray is not null)
            {
                ArrayPool<byte>.Shared.Return(rentedArray);
            }
        }
    }

    [Fact]
    public void
        GivenLargeFileExceedingBufferSize_WhenConvertingUsingPooledWriter_ThenReturnsCorrectContent()
    {
        var bytes = ToByteArrayMethods.ConvertUsingPooledWriter(fixture.LargeTestFile);

        Assert.Equal(fixture.LargeTestFileExpectedBytes, bytes);
    }

    [Fact]
    public async Task
        GivenLargeFileExceedingBufferSize_WhenConvertingUsingPooledWriterAsync_ThenReturnsCorrectContent()
    {
        var bytes = await ToByteArrayMethods.ConvertUsingPooledWriterAsync(fixture.LargeTestFile);

        Assert.Equal(fixture.LargeTestFileExpectedBytes, bytes);
    }

    [Fact]
    public async Task GivenSmallFile_WhenCallingConvertInChunksMemoryMapped_ThenReturnsCorrectContent()
    {
        using var md5Hasher = MD5.Create();
        await foreach (var chunk in ToByteArrayMethods.ConvertInChunksMemoryMapped(fixture.SmallTestFile,
            ToByteArrayMethods.DefaultBufferSize))
        {
            md5Hasher.TransformBlock(chunk, 0, chunk.Length, null, 0);
        }

        md5Hasher.TransformFinalBlock([], 0, 0);
        var hash = md5Hasher.Hash;

        Assert.Equal(fixture.SmallTestFileHash, hash);
    }

    [Fact]
    public async Task GivenLargeFile_WhenCallingConvertInChunksMemoryMapped_ThenReturnsCorrectContent()
    {
        using var md5Hasher = MD5.Create();
        await foreach (var chunk in ToByteArrayMethods.ConvertInChunksMemoryMapped(fixture.LargeTestFile,
            ToByteArrayMethods.DefaultBufferSize))
        {
            md5Hasher.TransformBlock(chunk, 0, chunk.Length, null, 0);
        }

        md5Hasher.TransformFinalBlock([], 0, 0);
        var hash = md5Hasher.Hash;

        Assert.Equal(fixture.LargeTestFileHash, hash);
    }

    [Fact]
    public async Task GivenFile_WhenCallingConvertInChunksMemoryMappedWithGreaterThanMaxArrayChunkSize_ThenThrowsArgumentException()
    {
        var func = async () =>
        {
            using var md5Hasher = MD5.Create();
            await foreach (var chunk in ToByteArrayMethods.ConvertInChunksMemoryMapped(fixture.SmallTestFile,
                Array.MaxLength + 1))
            {
                md5Hasher.TransformBlock(chunk, 0, chunk.Length, null, 0);
            }

            md5Hasher.TransformFinalBlock([], 0, 0);

            return md5Hasher.Hash;
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(func);
    }

    [Fact]
    public async Task GivenSmallFile_WhenCallingConvertInChunksFileStream_ThenReturnsCorrectContent()
    {
        using var md5Hasher = MD5.Create();
        await foreach (var chunk in ToByteArrayMethods.ConvertInChunksFileStream(fixture.SmallTestFile,
            ToByteArrayMethods.DefaultBufferSize))
        {
            md5Hasher.TransformBlock(chunk, 0, chunk.Length, null, 0);
        }

        md5Hasher.TransformFinalBlock([], 0, 0);
        var hash = md5Hasher.Hash;

        Assert.Equal(fixture.SmallTestFileHash, hash);
    }

    [Fact]
    public async Task GivenLargeFile_WhenCallingConvertInChunksFileStream_ThenReturnsCorrectContent()
    {
        using var md5Hasher = MD5.Create();
        await foreach (var chunk in ToByteArrayMethods.ConvertInChunksFileStream(fixture.LargeTestFile,
            ToByteArrayMethods.DefaultBufferSize))
        {
            md5Hasher.TransformBlock(chunk, 0, chunk.Length, null, 0);
        }

        md5Hasher.TransformFinalBlock([], 0, 0);
        var hash = md5Hasher.Hash;

        Assert.Equal(fixture.LargeTestFileHash, hash);
    }

    [Fact]
    public async Task GivenFile_WhenCallingConvertInChunksFileStreamWithGreaterThanMaxArrayChunkSize_ThenThrowsArgumentException()
    {
        var func = async () =>
        {
            using var md5Hasher = MD5.Create();
            await foreach (var chunk in ToByteArrayMethods.ConvertInChunksFileStream(fixture.SmallTestFile,
                Array.MaxLength + 1))
            {
                md5Hasher.TransformBlock(chunk, 0, chunk.Length, null, 0);
            }

            md5Hasher.TransformFinalBlock([], 0, 0);

            return md5Hasher.Hash;
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(func);
    }
}