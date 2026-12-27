using System.Globalization;

namespace Tests;

public class StringMethodsTests
{
    private const string TestString = "this is some string to use it for our example.";

    // ToUpper and the string searches follow the current culture, so the tests fix it.
    public StringMethodsTests() => CultureInfo.CurrentCulture = new CultureInfo("en-US");

    [Fact]
    public void StringMethodsPrintsTheResultOfEveryMethod()
    {
        var lines = ConsoleRunner.Run("StringMethods");

        Assert.Equal(
            [
                "me string to use it for our example.",
                "is some st",
                "2",
                "8",
                "13",
                "-1",
                "34",
                "5",
                "True",
                "False",
                "False",
                "this is so",
                "this is so to use it for our example.",
                "this is some UPDATED string to use it for our example.",
                "this is some string to use it for our example.",
                "THIS IS SOME STRING TO USE IT FOR OUR EXAMPLE.",
                "this is some string to use it for our example."
            ],
            lines);
    }

    [Fact]
    public void StringMethodsLeavesTheOriginalStringUnchanged()
        => Assert.Equal(TestString, ConsoleRunner.Run("StringMethods")[^1]);

    [Fact]
    public void PositionsGoFromZeroToLengthMinusOne()
    {
        Assert.Equal(46, TestString.Length);
        Assert.Equal('t', TestString[0]);
        Assert.Equal('.', TestString[TestString.Length - 1]);
        Assert.Throws<IndexOutOfRangeException>(() => TestString[TestString.Length]);
    }

    [Fact]
    public void AStartIndexOutsideTheStringThrows()
    {
        Assert.Equal("", TestString.Substring(46));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestString.Substring(47));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestString.Substring(40, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestString.IndexOf('s', 47));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestString.Remove(47));
        Assert.Throws<ArgumentOutOfRangeException>(() => TestString.Insert(47, "x"));
    }

    [Fact]
    public void LastIndexOfWithAStartIndexSearchesTowardTheBeginning()
    {
        Assert.Equal(34, TestString.LastIndexOf('o'));
        Assert.Equal(31, TestString.LastIndexOf('o', 33));
        Assert.Equal(34, TestString.IndexOf('o', 33));
    }

    [Fact]
    public void OnlyTheOrdinalSearchComparesCharacterByCharacter()
    {
        const string withSoftHyphen = "so\u00ADme";

        bool startsWith = withSoftHyphen.StartsWith("some");
        bool startsWithOrdinal = withSoftHyphen.StartsWith("some", StringComparison.Ordinal);
        bool contains = withSoftHyphen.Contains("some");

        Assert.Equal(0, withSoftHyphen.IndexOf("some"));
        Assert.Equal(-1, withSoftHyphen.IndexOf("some", StringComparison.Ordinal));
        Assert.True(startsWith);
        Assert.False(startsWithOrdinal);
        Assert.False(contains);
    }

    [Theory]
    [InlineData("Jane Doe", "Jane", "Doe")]
    [InlineData("Jane Mary Doe", "Jane", "Mary Doe")]
    public void NameLastNameSeparationSplitsAtTheFirstSpace(string fullName, string name, string lastName)
    {
        var lines = ConsoleRunner.Run("NameLastNameSeparation", fullName);

        Assert.Equal(["Enter your full name, blank space separated", name, lastName], lines);
    }

    [Fact]
    public void NameLastNameSeparationFailsWithoutASpace()
        => Assert.Throws<ArgumentOutOfRangeException>(() => ConsoleRunner.Run("NameLastNameSeparation", "Jane"));

    [Fact]
    public void RemovedWordsFromSentenceRemovesTheFirstAndTheLastWord()
    {
        var lines = ConsoleRunner.Run("RemovedWordsFromSentence", "This is a new sentence with several words.");

        Assert.Equal(["Enter your sentence: ", "is a new sentence with several"], lines);
    }

    [Theory]
    [InlineData("Hello")]
    [InlineData("Hello world")]
    public void RemovedWordsFromSentenceFailsWithFewerThanThreeWords(string sentence)
        => Assert.Throws<ArgumentOutOfRangeException>(() => ConsoleRunner.Run("RemovedWordsFromSentence", sentence));
}
