using ConcatenateStrings;

namespace Tests;

public class StringConcatenationUnitTest
{
    private const string Foo = "Morning!";
    private const string Bar = "Nice day for fishing, ain't it?";
    private const string Expected = "Morning! Nice day for fishing, ain't it?";

    [Fact]
    public void WhenUsingPlusOperator_ThenStringsAreConcatenated()
    {
        Assert.Equal(Expected, StringConcatenationExamples.Plus(Foo, Bar));
        Assert.Equal(Expected, StringConcatenationExamples.PlusWithLiterals());
    }

    [Fact]
    public void WhenPlusFollowsString_ThenNumbersAreConcatenatedUnlessInParentheses()
    {
        Assert.Equal("Fish caught: 23", StringConcatenationExamples.PlusWithNumbers(2, 3));
        Assert.Equal("Fish caught: 5", StringConcatenationExamples.PlusWithNumbersInParentheses(2, 3));
    }

    [Fact]
    public void WhenUsingPlusEqualsOperator_ThenStringsAreConcatenated()
    {
        Assert.Equal(Expected, StringConcatenationExamples.PlusEquals([Foo, " ", Bar]));
    }

    [Fact]
    public void WhenUsingFormat_ThenStringsAreConcatenated()
    {
        Assert.Equal(Expected, StringConcatenationExamples.Format(Foo, Bar));
    }

    [Fact]
    public void WhenFormatArgumentIsMissing_ThenFormatExceptionIsThrown()
    {
        Assert.Throws<FormatException>(() => StringConcatenationExamples.FormatWithMissingArgument(Foo, Bar));
    }

    [Fact]
    public void WhenUsingConcat_ThenStringsAreConcatenated()
    {
        Assert.Equal(Expected, StringConcatenationExamples.Concat(Foo, Bar));
    }

    [Fact]
    public void WhenConcatOperandIsNull_ThenItIsTreatedAsEmptyString()
    {
        Assert.Equal("Morning! ", StringConcatenationExamples.Concat(Foo, null));
    }

    [Fact]
    public void WhenConcatReceivesCollection_ThenElementsAreConcatenatedWithoutSeparator()
    {
        Assert.Equal("Morning!Nice day", StringConcatenationExamples.ConcatCollection(["Morning!", "Nice day"]));
    }

    [Fact]
    public void WhenUsingInterpolation_ThenStringsAreConcatenated()
    {
        Assert.Equal(Expected, StringConcatenationExamples.Interpolation(Foo, Bar));
    }

    [Fact]
    public void WhenUsingJoin_ThenStringsAreConcatenatedWithSeparator()
    {
        Assert.Equal(Expected, StringConcatenationExamples.Join([Foo, Bar]));
    }

    [Fact]
    public void WhenJoiningNumbers_ThenNumbersAreSeparatedByComma()
    {
        Assert.Equal("1,2,3", StringConcatenationExamples.JoinNumbers([1, 2, 3]));
    }

    [Fact]
    public void WhenUsingStringBuilder_ThenStringsAreConcatenated()
    {
        Assert.Equal(Expected, StringConcatenationExamples.Append(Foo, Bar));
    }

    [Fact]
    public void WhenAppendingManyStrings_ThenBothWaysGiveTheSameResult()
    {
        Assert.Equal(MemoryComparison.AppendWithPlusEquals(100), MemoryComparison.AppendWithStringBuilder(100));
    }

    [Fact]
    public void WhenAppendingManyStrings_ThenStringBuilderAllocatesLess()
    {
        long plusEquals = MemoryComparison.MeasureAllocatedBytes(() => MemoryComparison.AppendWithPlusEquals(100));
        long stringBuilder = MemoryComparison.MeasureAllocatedBytes(() => MemoryComparison.AppendWithStringBuilder(100));

        Assert.True(stringBuilder < plusEquals);
    }
}
