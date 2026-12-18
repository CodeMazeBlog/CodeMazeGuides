namespace Tests;

public class ExampleTestCases
{
    [Theory]
    [InlineData("hello")]
    [InlineData("HELLO")]
    [InlineData("Olá")]
    public void GivenAText_WhenUsedLinqIsOnlyLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = LinqStringChecker.IsOnlyLetters(text);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("HELLO")]
    public void GivenAText_WhenUsedLinqIsOnlyAsciiLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = LinqStringChecker.IsOnlyAsciiLetters(text);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("Olá")]
    [InlineData("2611")]
    public void GivenAText_WhenUsedLinqIsOnlyAsciiLettersCheck_ThenShouldReturnFalse(string text)
    {
        var isOnlyLetters = LinqStringChecker.IsOnlyAsciiLetters(text);

        Assert.False(isOnlyLetters);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("Ol\u00E1")]
    [InlineData("\U0001D49Cbc")]
    public void GivenAText_WhenUsedRuneIsOnlyLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = LinqStringChecker.IsOnlyLettersByRune(text);

        Assert.True(isOnlyLetters);
    }

    [Fact]
    public void GivenALetterOutsideTheBmp_WhenUsedCharIsLetterCheck_ThenShouldReturnFalse()
    {
        var isOnlyLetters = LinqStringChecker.IsOnlyLetters("\U0001D49Cbc");

        Assert.False(isOnlyLetters);
    }

    [Fact]
    public void GivenADecomposedAccent_WhenNormalizedFirst_ThenShouldReturnTrue()
    {
        var decomposed = "Ola\u0301";

        Assert.False(LinqStringChecker.IsOnlyLetters(decomposed));
        Assert.True(LinqStringChecker.IsOnlyLetters(decomposed.Normalize()));
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("HELLO")]
    [InlineData("Olá")]
    public void GivenAText_WhenUsedRegexIsOnlyLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = RegexStringChecker.IsOnlyLetters(text);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("HELLO")]
    public void GivenAText_WhenUsedRegexIsOnlyAsciiLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = RegexStringChecker.IsOnlyAsciiLetters(text);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("OLÁ")]
    [InlineData("2611")]
    [InlineData("abc\n")]
    public void GivenAText_WhenUsedRegexIsOnlyAsciiLettersCheck_ThenShouldReturnFalse(string text)
    {
        var isOnlyLetters = RegexStringChecker.IsOnlyAsciiLetters(text);

        Assert.False(isOnlyLetters);
    }

    [Theory]
    [InlineData("abc\n")]
    [InlineData("")]
    public void GivenATrailingNewlineOrEmptyText_WhenUsedRegexIsOnlyLettersCheck_ThenShouldReturnFalse(string text)
    {
        var isOnlyLetters = RegexStringChecker.IsOnlyLetters(text);

        Assert.False(isOnlyLetters);
    }

    [Fact]
    public void GivenAnEmptyText_WhenUsedLinqIsOnlyLettersCheck_ThenShouldReturnTrue()
    {
        var isOnlyLetters = LinqStringChecker.IsOnlyLetters(string.Empty);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("HELLO")]
    public void GivenAText_WhenUsedNativePatternMatchingIsOnlyAsciiLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = NativeStringChecker.IsOnlyAsciiLettersByPatternMatching(text);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("OLÁ")]
    [InlineData("2611")]
    public void GivenAText_WhenUsedNativePatternMatchingIsOnlyAsciiLettersCheck_ThenShouldReturnFalse(string text)
    {
        var isOnlyLetters = NativeStringChecker.IsOnlyAsciiLettersByPatternMatching(text);

        Assert.False(isOnlyLetters);
    }

    [Theory]
    [InlineData("hello")]
    [InlineData("HELLO")]
    public void GivenAText_WhenUsedSwitchCaseNativeIsOnlyAsciiLettersCheck_ThenShouldReturnTrue(string text)
    {
        var isOnlyLetters = NativeStringChecker.IsOnlyAsciiLettersBySwitchCase(text);

        Assert.True(isOnlyLetters);
    }

    [Theory]
    [InlineData("OLÁ")]
    [InlineData("2611")]
    public void GivenAText_WhenUsedSwitchCaseNativeIsOnlyAsciiLettersCheck_ThenShouldReturnFalse(string text)
    {
        var isOnlyLetters = NativeStringChecker.IsOnlyAsciiLettersBySwitchCase(text);

        Assert.False(isOnlyLetters);
    }
}
