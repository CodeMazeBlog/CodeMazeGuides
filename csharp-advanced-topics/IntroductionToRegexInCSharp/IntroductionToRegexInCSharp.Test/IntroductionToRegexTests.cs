using System.Text.RegularExpressions;
using Xunit;

namespace IntroductionToRegexInCSharp.Test;

public class IntroductionToRegexTests
{
    [Fact]
    public void WhenUsingSimpleRegex_ThenIsMatch()
    {
        var regex = new Regex("a");
        var isMatch = regex.IsMatch("Learn C# language");

        Assert.True(isMatch);
    }

    [Fact]
    public void WhenUsingSimpleRegex_ThenMatchesCount()
    {
        var regex = new Regex("a");
        var matches = regex.Matches("Learn C# language");

        Assert.Equal(3, matches.Count);
    }

    [Fact]
    public void WhenUsingCount_ThenReturnsNumberOfMatches()
    {
        var regex = new Regex("a");
        var count = regex.Count("Learn C# language");

        Assert.Equal(3, count);
    }

    [Fact]
    public void WhenUsingStaticIsMatch_ThenNoInstanceIsNeeded()
    {
        var isMatch = Regex.IsMatch("Learn C# language", "a");

        Assert.True(isMatch);
    }

    [Fact]
    public void WhenUsingRegexAnchors_ThenMatchEntireString()
    {
        var regex = new Regex("^hello$");
        var isMatch = regex.IsMatch("hello");
        Assert.True(isMatch);

        isMatch = regex.IsMatch("hello world");
        Assert.False(isMatch);
    }

    [Fact]
    public void WhenInputEndsWithNewLine_ThenOnlyTheStrictAnchorRejectsIt()
    {
        var regex = new Regex("^hello$");
        var isMatch = regex.IsMatch("hello\n");
        Assert.True(isMatch);

        var strictRegex = new Regex(@"^hello\z");
        isMatch = strictRegex.IsMatch("hello\n");
        Assert.False(isMatch);
    }

    [Fact]
    public void WhenUsingCharacterClasses_ThenMatchOnlyDigits()
    {
        var regex = new Regex(@"\d");
        var matches = regex.Matches(@"9841 Shadow Way St
                                    Sunland, California(CA)");

        Assert.Equal(4, matches.Count);
        Assert.Equal("9", matches[0].Value);
        Assert.Equal("8", matches[1].Value);
        Assert.Equal("4", matches[2].Value);
        Assert.Equal("1", matches[3].Value);
    }

    [Fact]
    public void WhenUsingDigitClass_ThenNonAsciiDigitsMatchToo()
    {
        var regex = new Regex(@"\d");
        var isMatch = regex.IsMatch("\u0663"); // ARABIC-INDIC DIGIT THREE
        Assert.True(isMatch);

        var asciiRegex = new Regex("[0-9]");
        isMatch = asciiRegex.IsMatch("\u0663");
        Assert.False(isMatch);
    }

    [Fact]
    public void WhenUsingQuantifiers_ThenMatchOneOrMoreNumbers()
    {
        var regex = new Regex(@"\d+");
        var match = regex.Match(@"9841 Shadow Way St
                                    Sunland, California(CA)");

        Assert.Equal("9841", match.Value);
    }

    [Fact]
    public void WhenThereIsNoMatch_ThenSuccessIsFalse()
    {
        var regex = new Regex(@"\d+");
        var match = regex.Match("Shadow Way St");

        Assert.False(match.Success);
        Assert.Equal(string.Empty, match.Value);
    }

    [Fact]
    public void WhenUsingASet_ThenMatchOneOfTheElements()
    {
        var regex = new Regex("[sg]old");
        var matches = regex.Matches("sold cold gold");

        Assert.Equal(2, matches.Count);
        Assert.Equal("sold", matches[0].Value);
        Assert.Equal("gold", matches[1].Value);
    }

    [Fact]
    public void WhenUsingASetWithACharacterClass_ThenMatchLettersAndDigits()
    {
        var regex = new Regex(@"[ae\d]");
        var matches = regex.Matches("abe7");

        Assert.Equal(["a", "e", "7"], matches.Select(m => m.Value));
    }

    [Fact]
    public void WhenUsingRange_ThenMatchAllElementsIncluded()
    {
        var regex = new Regex("[a-d]+");
        var match = regex.Match("abcdefghi");

        Assert.Equal("abcd", match.Value);
    }

    [Fact]
    public void WhenUsingExclusionRange_ThenMatchNoneOfTheElementsIncluded()
    {
        var regex = new Regex("[^a-d]+");
        var match = regex.Match("abcdefghi");

        Assert.Equal("efghi", match.Value);
    }

    [Fact]
    public void WhenUsingCaptureGroups_ThenExtractsDefiningGroups()
    {
        var regex = new Regex(@"^(\w+)\.(\w{3})$");
        var match = regex.Match("test_file_name.txt");

        Assert.Equal("test_file_name", match.Groups[1].Value);
        Assert.Equal("txt", match.Groups[2].Value);
    }

    [Fact]
    public void WhenFileNameHasASpaceOrAHyphen_ThenCaptureGroupPatternDoesNotMatch()
    {
        var regex = new Regex(@"^(\w+)\.(\w{3})$");

        var isMatch = regex.IsMatch("my file.txt");
        Assert.False(isMatch);

        isMatch = regex.IsMatch("my-file.txt");
        Assert.False(isMatch);
    }

    [Fact]
    public void WhenUsingNamedGroups_ThenExtractsGroupsByName()
    {
        var regex = new Regex(@"^(?<name>\w+)\.(?<extension>\w{3})$");
        var match = regex.Match("test_file_name.txt");

        Assert.Equal("test_file_name", match.Groups["name"].Value);
        Assert.Equal("txt", match.Groups["extension"].Value);
    }

    [Fact]
    public void WhenUsingEscape_ThenSpecialCharactersMatchLiterally()
    {
        var pattern = Regex.Escape("1+1=2");
        var isMatch = Regex.IsMatch("Is 1+1=2?", pattern);

        Assert.True(isMatch);
    }

    [Fact]
    public void WhenNotEscaped_ThenPlusActsAsQuantifier()
    {
        var isMatch = Regex.IsMatch("Is 1+1=2?", "1+1=2");

        Assert.False(isMatch);
    }

    [Fact]
    public void WhenUsingReplace_ThenAllOccurencesAreReplaced()
    {
        var regex = new Regex(@"</?\w+>");
        var result = regex.Replace("<b>Hello, <i>world</i></b>", string.Empty);

        Assert.Equal("Hello, world", result);
    }

    [Fact]
    public void WhenTagHasAttributes_ThenReplacePatternLeavesItInPlace()
    {
        var regex = new Regex(@"</?\w+>");
        var result = regex.Replace("<a href=\"https://code-maze.com\">Code Maze</a>", string.Empty);

        Assert.Equal("<a href=\"https://code-maze.com\">Code Maze", result);
    }

    [Fact]
    public void WhenReplacingWithGroupReferences_ThenPartsAreReordered()
    {
        var regex = new Regex(@"(\d{4})-(\d{2})-(\d{2})");
        var result = regex.Replace("Released on 2022-06-05", "$3/$2/$1");

        Assert.Equal("Released on 05/06/2022", result);
    }

    [Fact]
    public void WhenUsingSplit_ThenSplitsOnEverySeparator()
    {
        var regex = new Regex(@"[,;\s]+");
        var parts = regex.Split("red, green;blue  yellow");

        string[] expected = ["red", "green", "blue", "yellow"];
        Assert.Equal(expected, parts);
    }

    [Fact]
    public void WhenSplitPatternHasACaptureGroup_ThenSeparatorsAreKept()
    {
        var parts = Regex.Split("a1b22c", @"(\d+)");

        string[] expected = ["a", "1", "b", "22", "c"];
        Assert.Equal(expected, parts);
    }

    [Fact]
    public void WhenUsingIgnoreCase_ThenMatchesAnyCase()
    {
        var regex = new Regex("hello", RegexOptions.IgnoreCase);
        var isMatch = regex.IsMatch("Hello World");

        Assert.True(isMatch);
    }

    [Fact]
    public void WhenUsingMultiline_ThenAnchorsMatchOnEveryLine()
    {
        var regex = new Regex(@"^\d+", RegexOptions.Multiline);
        var matches = regex.Matches("10 apples\n20 pears\n30 plums");

        Assert.Equal(3, matches.Count);
    }

    [Fact]
    public void WhenNotUsingAnyNewLine_ThenDollarLeavesTheCarriageReturn()
    {
        var regex = new Regex(".+$", RegexOptions.Multiline);
        var match = regex.Match("foo\r\nbar");

        Assert.Equal("foo\r", match.Value);
    }

    [Fact]
    public void WhenUsingAnyNewLine_ThenDollarHandlesWindowsLineEndings()
    {
        var regex = new Regex(".+$", RegexOptions.Multiline | RegexOptions.AnyNewLine);
        var match = regex.Match("foo\r\nbar");

        Assert.Equal("foo", match.Value);
    }

    [Fact]
    public void WhenNoTimeoutIsSet_ThenRegexNeverTimesOut()
    {
        var regex = new Regex("a");

        Assert.Equal(Regex.InfiniteMatchTimeout, regex.MatchTimeout);
    }

    [Fact]
    public void WhenPatternBacktracksCatastrophically_ThenTimeoutStopsIt()
    {
        var regex = new Regex(@"^(a+)+$", RegexOptions.None, TimeSpan.FromSeconds(1));
        var input = new string('a', 40) + "!";

        Assert.Throws<RegexMatchTimeoutException>(() => regex.IsMatch(input));
    }

    [Fact]
    public void WhenUsingNonBacktracking_ThenSamePatternReturnsFalse()
    {
        var regex = new Regex(@"^(a+)+$", RegexOptions.NonBacktracking, TimeSpan.FromSeconds(1));
        var input = new string('a', 40) + "!";
        var isMatch = regex.IsMatch(input);

        Assert.False(isMatch);
    }

    [Fact]
    public void WhenUsingNonBacktrackingWithABackreference_ThenItIsNotSupported()
    {
        Assert.Throws<NotSupportedException>(() => new Regex(@"(\w)\1", RegexOptions.NonBacktracking));
    }
}
