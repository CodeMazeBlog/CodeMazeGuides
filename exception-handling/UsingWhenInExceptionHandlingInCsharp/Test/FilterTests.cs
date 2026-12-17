using System.Net;
using UsingWhenInExceptionHandlingInCsharp;
using Xunit;

namespace Test;

public class FilterTests
{
    private static string RunInterface(string input)
    {
        var originalIn = Console.In;
        var originalOut = Console.Out;
        var output = new StringWriter();

        try
        {
            Console.SetIn(new StringReader(input));
            Console.SetOut(output);

            Assert.Throws<FormatException>(Application.Interface);
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }

        return output.ToString();
    }

    [Fact]
    public void GivenTextForTheNumber_WhenInterfaceRuns_ThenSpecialNumberHandlerRuns()
    {
        var output = RunInterface("1One\n");

        Assert.Contains("The input string '1One' was not in a correct format.", output);
        Assert.Contains("Special number error", output);
    }

    [Fact]
    public void GivenTextForTheBoolean_WhenInterfaceRuns_ThenLotteryHandlerRuns()
    {
        var output = RunInterface("12345\nmaybe\n");

        Assert.Contains("Lottery participant error", output);
    }

    [Fact]
    public void GivenWrongDate_WhenInterfaceRuns_ThenDateOfBirthHandlerRuns()
    {
        var output = RunInterface("12345\nTrue\nx\n");

        Assert.Contains("Date of birth error", output);
    }

    [Theory]
    [InlineData("xyz")]
    [InlineData("50CC9E7C-D44B-48FF-947F-B7745F5E6B5")]
    public void GivenMalformedGuid_WhenInterfaceRuns_ThenGuidHandlerRuns(string guid)
    {
        var output = RunInterface($"12345\nTrue\nFriday, April 10, 2009\n{guid}\n");

        Assert.Contains("Guid error", output);
    }

    [Fact]
    public void GivenTextWithLetters_WhenReadIntFormatMessageRuns_ThenMessageNamesTheInput()
    {
        var message = FilterBehavior.ReadIntFormatMessage("1One");

        Assert.Equal("The input string '1One' was not in a correct format.", message);
    }

    [Fact]
    public void GivenNotFound_WhenHandleNotFoundRuns_ThenFilterHandlesIt()
    {
        var result = FilterBehavior.HandleNotFound(HttpStatusCode.NotFound);

        Assert.Equal("No such order, we show an empty list", result);
    }

    [Fact]
    public void GivenOtherStatus_WhenHandleNotFoundRuns_ThenExceptionLeavesTheMethod()
    {
        var ex = Assert.Throws<HttpRequestException>(() => FilterBehavior.HandleNotFound(HttpStatusCode.BadRequest));

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
    }

    [Fact]
    public void GivenAFilterAndACatch_WhenCompareStacksRuns_ThenOnlyTheFilterSeesTheThrowingMethod()
    {
        var log = FilterBehavior.CompareStacks();

        Assert.Equal(
            ["filter: ParseOrderId on the stack = True", "catch: ParseOrderId on the stack = False"],
            log);
    }

    [Fact]
    public void GivenAFilterThatReturnsFalse_WhenLogWithoutCatchingRuns_ThenOuterCatchHandlesIt()
    {
        var log = FilterBehavior.LogWithoutCatching();

        Assert.Equal(
            ["logged: The input string 'A-17' was not in a correct format.", "outer catch"],
            log);
    }

    [Fact]
    public void GivenAFilterThatThrows_WhenFilterThatThrowsRuns_ThenOuterCatchGetsTheOriginalException()
    {
        var log = FilterBehavior.FilterThatThrows();

        Assert.Equal(["outer catch: FormatException"], log);
    }
}
