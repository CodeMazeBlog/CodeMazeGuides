using Try_Catch;
using Xunit;

namespace Tests;

public class Tests
{
    private readonly TryCatchSampleSetup _tryCatchSampleSetup = new();

    [Fact]
    public void GivenMultipleCatchSetup_WhenExceptionIsRaised_ThenFirstMatchingCatchRuns()
    {
        var lines = Run(() => _tryCatchSampleSetup.MultipleCatchSetup());

        Assert.Equal(["First catch: Index was outside the bounds of the array."], lines);
    }

    [Fact]
    public void GivenParseCounter_WhenInputIsNumber_ThenReturnNumber()
    {
        Assert.Equal(42, _tryCatchSampleSetup.ParseCounter("42"));
    }

    [Fact]
    public void GivenParseCounter_WhenInputIsNotNumber_ThenRethrowSameException()
    {
        var exception = Assert.Throws<FormatException>(() => _tryCatchSampleSetup.ParseCounter("twelve"));

        Assert.Contains("Parse", exception.StackTrace);
    }

    [Fact]
    public void GivenParseCounter_WhenNumberIsTooLarge_ThenThrowNewExceptionWithInnerException()
    {
        var exception = Assert.Throws<ArgumentException>(() => _tryCatchSampleSetup.ParseCounter("99999999999"));

        Assert.IsType<OverflowException>(exception.InnerException);
    }

    [Fact]
    public void GivenFinallySetup_WhenNoExceptionIsRaised_ThenTryAndFinallyRun()
    {
        var lines = Run(() => _tryCatchSampleSetup.FinallySetup(10));

        Assert.Equal(
            ["try: starting the report", "try: the result is 300", "finally: closing the report"], lines);
    }

    [Fact]
    public void GivenFinallySetup_WhenExceptionIsCaught_ThenFinallyRunsAfterCatch()
    {
        var lines = Run(() => _tryCatchSampleSetup.FinallySetup(0));

        Assert.Equal(
            ["try: starting the report", "catch: Attempted to divide by zero.", "finally: closing the report"], lines);
    }

    [Fact]
    public void GivenNestedCatchSetup_WhenInnerCatchMatches_ThenOuterTryContinues()
    {
        var lines = Run(() => _tryCatchSampleSetup.NestedCatchSetup(10));

        Assert.Equal(
            ["Inner catch: Index was outside the bounds of the array.", "The outer try block continues."], lines);
    }

    [Fact]
    public void GivenNestedCatchSetup_WhenInnerCatchDoesNotMatch_ThenOuterCatchRuns()
    {
        var lines = Run(() => _tryCatchSampleSetup.NestedCatchSetup(0));

        Assert.Equal(["Outer catch: Attempted to divide by zero."], lines);
    }

    [Theory]
    [InlineData(0, "First catch: Attempted to divide by zero.")]
    [InlineData(10, "Last catch: something else went wrong.")]
    public void GivenGeneralCatchSetup_WhenExceptionIsRaised_ThenMatchingCatchRuns(int divider, string expected)
    {
        var lines = Run(() => _tryCatchSampleSetup.GeneralCatchSetup(divider));

        Assert.Equal(expected, lines[^1]);
    }

    [Theory]
    [InlineData(0, "First catch: Attempted to divide by zero.")]
    [InlineData(10, "Last catch: Function does not accept floating point Not-a-Number values.")]
    public void GivenGeneralCatchSetupWithDefaultExceptionParameter_WhenExceptionIsRaised_ThenMatchingCatchRuns(
        int divider, string expected)
    {
        var lines = Run(() => _tryCatchSampleSetup.GeneralCatchSetupWithDefaultExceptionParameter(divider));

        Assert.Equal(expected, lines[^1]);
    }

    [Theory]
    [InlineData(-1, "The index cannot be negative.")]
    [InlineData(2, "The index must be smaller than the number of words.")]
    public void GivenExceptionFilterSetup_WhenIndexIsInvalid_ThenMessageNamesTheReason(int index, string expected)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => _tryCatchSampleSetup.ExceptionFilterSetup(["code", "maze"], index));

        Assert.Equal(expected, exception.Message);
        Assert.IsType<IndexOutOfRangeException>(exception.InnerException);
    }

    private static string[] Run(Action action)
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            action();
        }
        finally
        {
            Console.SetOut(original);
        }

        return writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }
}
