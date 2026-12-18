namespace Tests;

[TestClass]
public class Tests
{
    private const string ExpectedPath = @"C:\Users\User\Documents";
    
    private static readonly char PathSeparator = Path.DirectorySeparatorChar;
    private static readonly string PathUsingDirSeparator =
        $"C:{PathSeparator}Users{PathSeparator}User{PathSeparator}Documents";

    [TestMethod]
    public void GivenDoubleBackslash_WhenCallingMethod_ThenReturnEscapedFilePath()
    {
        Assert.AreEqual(ExpectedPath, BackslashMethods.UsingDoubleBackslash());
    }

    [TestMethod]
    public void GivenVerbatimStringLiteral_WhenCallingMethod_ThenReturnFilePathWithVerbatimString()
    {
        Assert.AreEqual(ExpectedPath, BackslashMethods.UsingVerbatimStringLiteral());
    }

    [TestMethod]
    public void GivenUnicodeEscapeSequence_WhenCallingMethod_ThenReturnFilePathWithUnicodeEscape()
    {
        Assert.AreEqual(ExpectedPath, BackslashMethods.UsingUnicodeEscapeSequence());
    }

    [TestMethod]
    public void GivenStringFormatMethod_WhenCallingMethod_ThenReturnFormattedFilePath()
    {   
        Assert.AreEqual(PathUsingDirSeparator, BackslashMethods.UsingStringFormat());
    }

    [TestMethod]
    public void GivenStringInterpolation_WhenCallingMethod_ThenReturnInterpolatedFilePath()
    {
        Assert.AreEqual(PathUsingDirSeparator, BackslashMethods.UsingStringInterpolation());
    }

    [TestMethod]
    public void GivenRawStringLiteral_WhenCallingMethod_ThenReturnFilePathWithRawString()
    {
        Assert.AreEqual(ExpectedPath, BackslashMethods.UsingRawStringLiterals());
    }

    [TestMethod]
    public void GivenDoubleBackslash_WhenCountingCharacters_ThenEachPairIsOneCharacter()
    {
        Assert.AreEqual(23, BackslashMethods.UsingDoubleBackslash().Length);
    }

    [TestMethod]
    public void GivenRegexPattern_WhenInputHasBackslash_ThenMatch()
    {
        Assert.IsTrue(BackslashMethods.ContainsBackslash(ExpectedPath));
        Assert.IsTrue(BackslashMethods.ContainsBackslashUsingVerbatimPattern(ExpectedPath));
    }

    [TestMethod]
    public void GivenRegexPattern_WhenInputHasNoBackslash_ThenNoMatch()
    {
        Assert.IsFalse(BackslashMethods.ContainsBackslash("C:/Users/User/Documents"));
        Assert.IsFalse(BackslashMethods.ContainsBackslashUsingVerbatimPattern("C:/Users/User/Documents"));
    }

    [TestMethod]
    public void GivenBackslash_WhenEscapingForRegex_ThenBackslashIsDoubled()
    {
        Assert.AreEqual(@"C:\\Users", BackslashMethods.EscapeForRegex(@"C:\Users"));
    }
}