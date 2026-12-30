using GetNumberOfLinesInTextFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GetNumberOfLinesInTextFileUnitTests;

[TestClass]
public class NumberOfLinesInTextFileUnitTests
{
    private const string FileName = "SmallFile.txt";

    [TestMethod]
    public void GivenFileName_WhenCountingLinesUsingReadAllLinesMethod_ThenReturnCorrectNumberOfLines()
    {
        var result = FileHelper.CountLinesUsingReadAllLinesMethod(FileName);

        Assert.AreEqual(7, result, "The method should return the correct number of lines in the file.");
    }

    [TestMethod]
    public void GivenFileName_WhenCountingLinesUsingStreamReader_ThenReturnCorrectNumberOfLines()
    {
        var result = FileHelper.CountLinesUsingStreamReader(FileName);

        Assert.AreEqual(7, result, "The method should return the correct number of lines in the file.");
    }

    [TestMethod]
    public void GivenFileName_WhenCountingLinesUsingReadLinesMethod_ThenReturnCorrectNumberOfLines()
    {
        var result = FileHelper.CountLinesUsingReadLinesMethod(FileName);

        Assert.AreEqual(7, result, "The method should return the correct number of lines in the file.");
    }

    [TestMethod]
    public void GivenFileName_WhenCountingLinesUsingBuffer_ThenReturnCorrectNumberOfLines()
    {
        var result = FileHelper.CountLinesUsingBuffer(FileName);

        Assert.AreEqual(7L, result, "The method should return the correct number of lines in the file.");
    }

    [TestMethod]
    public void GivenFileWithOneEmptyLine_WhenCountingNonBlankLines_ThenSkipTheEmptyLine()
    {
        var result = FileHelper.CountNonBlankLines(FileName);

        Assert.AreEqual(6, result, "The empty line should not be counted.");
    }

    [TestMethod]
    public void GivenFileWithLongLines_WhenCountingLines_ThenAllMethodsAgree()
    {
        const string largeFileName = "LargeFile.txt";

        Assert.AreEqual(18, FileHelper.CountLinesUsingReadAllLinesMethod(largeFileName));
        Assert.AreEqual(18, FileHelper.CountLinesUsingStreamReader(largeFileName));
        Assert.AreEqual(18, FileHelper.CountLinesUsingReadLinesMethod(largeFileName));
        Assert.AreEqual(18L, FileHelper.CountLinesUsingBuffer(largeFileName));
    }

    [TestMethod]
    public void GivenCarriageReturnsOnly_WhenCountingLines_ThenBufferMethodSeesOneLine()
    {
        var fileName = Path.GetTempFileName();

        try
        {
            File.WriteAllText(fileName, "one\rtwo\rthree");

            Assert.AreEqual(3, FileHelper.CountLinesUsingReadLinesMethod(fileName));
            Assert.AreEqual(1L, FileHelper.CountLinesUsingBuffer(fileName));
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [TestMethod]
    [DataRow("", 0)]
    [DataRow("one", 1)]
    [DataRow("one\n", 1)]
    [DataRow("one\ntwo", 2)]
    [DataRow("one\r\ntwo\r\n", 2)]
    [DataRow("one\ntwo\n\n", 3)]
    [DataRow("\n", 1)]
    [DataRow("one\n  \ntwo", 3)]
    public void GivenFileContent_WhenCountingLines_ThenAllMethodsAgree(string content, int expected)
    {
        var fileName = Path.GetTempFileName();

        try
        {
            File.WriteAllText(fileName, content);

            Assert.AreEqual(expected, FileHelper.CountLinesUsingReadAllLinesMethod(fileName));
            Assert.AreEqual(expected, FileHelper.CountLinesUsingStreamReader(fileName));
            Assert.AreEqual(expected, FileHelper.CountLinesUsingReadLinesMethod(fileName));
            Assert.AreEqual((long)expected, FileHelper.CountLinesUsingBuffer(fileName));
        }
        finally
        {
            File.Delete(fileName);
        }
    }
}
