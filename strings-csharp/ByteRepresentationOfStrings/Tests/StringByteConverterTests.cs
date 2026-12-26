using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Tests;

[TestClass]
public class StringByteConverterTests
{
    [TestMethod]
    public void GivenString_WhenToBytesConversion_ThenObtainCorrectBytes()
    {
        string inputString = "CodeMaze";
        byte[] expectedBytes = { 67, 0, 111, 0, 100, 0, 101, 0, 77, 0, 97, 0, 122, 0, 101, 0 };

        byte[] resultBytes = StringByteConverter.GetBytes(inputString);

        CollectionAssert.AreEqual(expectedBytes, resultBytes);
    }

    [TestMethod]
    public void GivenBytes_WhenToStringConversion_ThenObtainCorrectString()
    {
        byte[] inputBytes = { 67, 0, 111, 0, 100, 0, 101, 0, 77, 0, 97, 0, 122, 0, 101, 0 };
        string expectedString = "CodeMaze";

        string resultString = StringByteConverter.GetString(inputBytes);

        Assert.AreEqual(expectedString, resultString);
    }

    [TestMethod]
    public void GivenString_WhenToBytesAndBackConversion_ThenObtainOriginalString()
    {
        string inputString = "UnitTesting";

        byte[] resultBytes = StringByteConverter.GetBytes(inputString);
        string resultString = StringByteConverter.GetString(resultBytes);

        Assert.AreEqual(inputString, resultString);
    }

    [TestMethod]
    public void GivenNonAsciiString_WhenCafeWithNonAsciiChars_ThenObtainCorrectBytes()
    {
        string inputString = "Caféöäü€ß◄";
        byte[] expectedBytes = { 67, 0, 97, 0, 102, 0, 233, 0, 246, 0, 228, 0, 252, 0, 172, 32, 223, 0, 196, 37 };

        byte[] resultBytes = StringByteConverter.GetBytes(inputString);

        CollectionAssert.AreEqual(expectedBytes, resultBytes);
    }

    [TestMethod]
    public void GivenNonAsciiString_WhenToBytesAndBackConversion_ThenObtainOriginalString()
    {
        string expectedString = "Caféöäü€ß◄";

        byte[] resultBytes = StringByteConverter.GetBytes(expectedString);
        string resultString = StringByteConverter.GetString(resultBytes);

        Assert.AreEqual(expectedString, resultString);
    }

    [TestMethod]
    public void GivenNonAsciiCodeMazeString_WhenToBytesAndBackConversion_ThenObtainOriginalString()
    {
        string expectedString = "𝓒𝓸𝓭𝓮𝓜𝓪𝔃𝓮";

        byte[] resultBytes = StringByteConverter.GetBytes(expectedString);
        string resultString = StringByteConverter.GetString(resultBytes);

        Assert.AreEqual(expectedString, resultString);
    }

    [TestMethod]
    public void GivenNonAsciiString_WhenCafeWithNonAsciiCharsWithSpan_ThenObtainCorrectBytes()
    {
        string inputString = "Caféöäü€ß◄";
        byte[] expectedBytes = { 67, 0, 97, 0, 102, 0, 233, 0, 246, 0, 228, 0, 252, 0, 172, 32, 223, 0, 196, 37 };

        byte[] resultBytes = StringByteConverter.GetBytesWithSpan(inputString);

        CollectionAssert.AreEqual(expectedBytes, resultBytes);
    }

    [TestMethod]
    public void GivenNonAsciiString_WhenToBytesAndBackConversionWithSpan_ThenObtainOriginalString()
    {
        string expectedString = "Caféöäü€ß◄";

        byte[] resultBytes = StringByteConverter.GetBytesWithSpan(expectedString);
        string resultString = StringByteConverter.GetStringWithSpan(resultBytes);

        Assert.AreEqual(expectedString, resultString);
    }

    [TestMethod]
    public void GivenWellFormedString_WhenLittleEndianMachine_ThenRawBytesEqualUtf16LittleEndian()
    {
        if (!BitConverter.IsLittleEndian)
        {
            Assert.Inconclusive("The raw bytes follow the byte order of the machine.");
        }

        string inputString = "Café 𝓒";

        CollectionAssert.AreEqual(Encoding.Unicode.GetBytes(inputString), StringByteConverter.GetBytes(inputString));
    }

    [TestMethod]
    public void GivenLoneSurrogate_WhenToBytesAndBackConversion_ThenOnlyRawBytesKeepIt()
    {
        string inputString = "A\uD835B";

        string raw = StringByteConverter.GetString(StringByteConverter.GetBytes(inputString));
        string span = StringByteConverter.GetStringWithSpan(StringByteConverter.GetBytesWithSpan(inputString));
        string fixedOrder = StringByteConverter.GetStringFromLittleEndianBytes(
            StringByteConverter.GetLittleEndianBytes(inputString));
        string utf16 = Encoding.Unicode.GetString(Encoding.Unicode.GetBytes(inputString));
        string utf8 = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(inputString));

        Assert.AreEqual(inputString, raw);
        Assert.AreEqual(inputString, span);
        Assert.AreEqual(inputString, fixedOrder);
        Assert.AreEqual("A\uFFFDB", utf16);
        Assert.AreEqual("A\uFFFDB", utf8);
    }

    [TestMethod]
    public void GivenString_WhenLittleEndianConversion_ThenLowByteComesFirst()
    {
        byte[] expectedBytes = { 67, 0, 97, 0, 102, 0, 233, 0 };

        CollectionAssert.AreEqual(expectedBytes, StringByteConverter.GetLittleEndianBytes("Café"));
    }

    [TestMethod]
    public void GivenBytesInTheOtherByteOrder_WhenToStringConversion_ThenTextIsWrong()
    {
        byte[] bytes = StringByteConverter.GetBytes("AB");
        Span<ushort> units = MemoryMarshal.Cast<byte, ushort>(bytes);
        BinaryPrimitives.ReverseEndianness(units, units);

        Assert.AreEqual("\u4100\u4200", StringByteConverter.GetString(bytes));
    }

    [TestMethod]
    public void GivenOddByteCount_WhenToStringConversion_ThenBlockCopyThrowsAndSpanDropsTheLastByte()
    {
        byte[] bytes = { 65, 0, 66 };

        Assert.ThrowsExactly<ArgumentException>(() => StringByteConverter.GetString(bytes));
        Assert.AreEqual("A", StringByteConverter.GetStringWithSpan(bytes));
    }

    [TestMethod]
    public void GivenString_WhenHashingTheSpanDirectly_ThenHashEqualsHashOfTheArray()
    {
        string inputString = "Caféöäü€ß◄";

        byte[] fromArray = SHA256.HashData(StringByteConverter.GetBytes(inputString));
        byte[] fromSpan = SHA256.HashData(MemoryMarshal.AsBytes(inputString.AsSpan()));

        CollectionAssert.AreEqual(fromArray, fromSpan);
    }
}
