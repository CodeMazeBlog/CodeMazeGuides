using System.Text;
using App;

namespace Tests;

public class UTF8StringLiteralsTests
{
    private readonly UTF8Benchmarks _benchmarks = new();

    [Fact]
    public void WhenUsingBothSyntaxes_ThenBytesAreEqual()
    {
        var oldBytes = _benchmarks.OldSyntax();
        var newBytes = _benchmarks.NewSyntax().ToArray();

        Assert.Equal(oldBytes, newBytes);
    }

    [Fact]
    public void WhenUsingUtf8Literal_ThenNothingIsAllocated()
    {
        _ = _benchmarks.NewSyntax().Length;

        var before = GC.GetAllocatedBytesForCurrentThread();
        var length = _benchmarks.NewSyntax().Length;
        var after = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(12, length);
        Assert.Equal(0, after - before);
    }

    [Fact]
    public void WhenTextIsNotAscii_ThenLengthCountsBytesAndNotCharacters()
    {
        var byteCount = "café"u8.Length;

        Assert.Equal(4, "café".Length);
        Assert.Equal(5, byteCount);
    }

    [Fact]
    public void WhenLiteralsAreConcatenated_ThenOneSequenceIsReturned()
    {
        var bytes = ("Hello "u8 + "World!"u8).ToArray();

        Assert.Equal(_benchmarks.OldSyntax(), bytes);
    }

    [Theory]
    [InlineData("GET /articles HTTP/1.1", true)]
    [InlineData("POST /articles HTTP/1.1", false)]
    public void WhenRequestIsInspected_ThenGetIsRecognized(string request, bool expected)
    {
        var isGet = UTF8Examples.IsGetRequest(Encoding.UTF8.GetBytes(request));

        Assert.Equal(expected, isGet);
    }

    [Fact]
    public void WhenNameIsWrittenToSpan_ThenByteCountIsReturned()
    {
        Span<byte> buffer = stackalloc byte[64];

        var written = UTF8Examples.EncodeToBuffer("José", buffer);

        Assert.Equal(5, written);
        Assert.Equal("José", Encoding.UTF8.GetString(buffer[..written]));
    }
}
