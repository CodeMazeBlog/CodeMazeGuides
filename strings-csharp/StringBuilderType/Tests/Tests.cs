using System.Globalization;
using System.Text;
using StringBuilderType;
using Xunit;

namespace Tests;

public class Tests
{
    private readonly StringBuilderMethods _methods = new();

    [Fact]
    public void GivenAnEmptyBuilder_WhenAppendingCharacters_ThenCapacityGrowsInSteps()
    {
        var steps = _methods.TrackCapacity();

        Assert.Equal("Length: 1, Capacity: 16", steps[0]);
        Assert.Equal("Length: 17, Capacity: 32", steps[1]);
        Assert.Equal("Length: 8193, Capacity: 16192", steps[10]);
        Assert.Equal("Length: 16193, Capacity: 24192", steps[11]);
        Assert.Equal(12, steps.Count);
    }

    [Fact]
    public void WhenInstantiatingWithoutArguments_ThenLengthIsZeroAndCapacityIsSixteen()
    {
        var stringBuilder = _methods.Instantiate()[0];

        Assert.Equal(0, stringBuilder.Length);
        Assert.Equal(16, stringBuilder.Capacity);
        Assert.Equal(int.MaxValue, stringBuilder.MaxCapacity);
    }

    [Fact]
    public void WhenInstantiatingWithMaxCapacity_ThenBothCapacitiesAreSet()
    {
        var stringBuilder = _methods.Instantiate()[2];

        Assert.Equal(30, stringBuilder.Capacity);
        Assert.Equal(100, stringBuilder.MaxCapacity);
    }

    [Fact]
    public void GivenALongerText_WhenInstantiatingWithCapacity_ThenTheWholeTextFits()
    {
        var stringBuilder = _methods.Instantiate()[4];

        Assert.Equal(34, stringBuilder.Length);
        Assert.Equal(34, stringBuilder.Capacity);
    }

    [Fact]
    public void WhenInstantiatingFromASubstring_ThenTheBuilderHoldsOnlyThatPart()
    {
        var stringBuilder = _methods.Instantiate()[5];

        Assert.Equal("instantiate a StringBuilder", stringBuilder.ToString());
    }

    [Fact]
    public void GivenAMaxCapacity_WhenAppendingAStringPastIt_ThenThrows()
    {
        var stringBuilder = new StringBuilder(30, 100);

        Assert.Throws<ArgumentOutOfRangeException>(() => stringBuilder.Append(new string('x', 101)));
    }

    [Fact]
    public void WhenMakingLengthSmaller_ThenTheEndOfTheTextIsCutOff()
    {
        var stringBuilder = new StringBuilder("Hello!");
        stringBuilder.Length--;

        Assert.Equal("Hello", stringBuilder.ToString());
    }

    [Fact]
    public void WhenConvertingToString_ThenReturnsTheText()
    {
        Assert.Equal("Adding Text to a StringBuilder.", _methods.ConvertToString());
    }

    [Fact]
    public void WhenAppending_ThenTheTextIsAddedToTheEnd()
    {
        Assert.Equal("Welcome, I hope you learned something.", _methods.Append().ToString());
    }

    [Fact]
    public void WhenAppendingAnInterpolatedString_ThenTheValuesAreInTheText()
    {
        Assert.Equal("Welcome, Ana! You have 12 lessons left.", _methods.AppendInterpolatedString().ToString());
    }

    [Fact]
    public void WhenAppendingLines_ThenLineTerminatorsAreAdded()
    {
        var expected = $"Welcome,{Environment.NewLine}{Environment.NewLine}I hope you learned something.";

        Assert.Equal(expected, _methods.AppendLine().ToString());
    }

    [Fact]
    public void WhenAppendingAFormat_ThenTheGivenCultureIsUsed()
    {
        const string expected = "Welcome, to register for the full class, you need to pay a sum of $157.00";

        Assert.Equal(expected, _methods.AppendFormat().ToString());
    }

    [Fact]
    public void WhenAppendingAFormatWithoutACulture_ThenTheCurrentCultureIsUsed()
    {
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");

        var text = new StringBuilder().AppendFormat("{0:C}", 157).ToString();

        Assert.StartsWith("157,00", text);
        Assert.EndsWith("\u20AC", text);
    }

    [Fact]
    public void WhenInserting_ThenTheTextIsAtTheIndex()
    {
        Assert.Equal("Hi, welcome to our blog", _methods.Insert().ToString());
    }

    [Fact]
    public void WhenReplacing_ThenTheNewValueIsInTheText()
    {
        Assert.Equal("Welcome, I hope you gained something", _methods.Replace().ToString());
    }

    [Fact]
    public void WhenRemoving_ThenTheCharactersAreGone()
    {
        Assert.Equal("I hope you learned something today", _methods.Remove().ToString());
    }

    [Fact]
    public void WhenClearing_ThenLengthIsZeroAndTheBuilderKeepsMemory()
    {
        var stringBuilder = _methods.Clear();

        Assert.Equal(0, stringBuilder.Length);
        Assert.True(stringBuilder.Capacity > 16);
    }

    [Fact]
    public void WhenComparingAppends_ThenTheCountsMatchTheArticle()
    {
        var (finalLength, charactersInStrings, builderCapacity) = _methods.CompareAppends();

        Assert.Equal(2894, finalLength);
        Assert.Equal(1_400_495, charactersInStrings);
        Assert.Equal(4096, builderCapacity);
    }
}
