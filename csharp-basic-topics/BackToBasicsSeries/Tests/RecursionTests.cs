using System.Globalization;

namespace Tests;

public class RecursionTests
{
    [Theory]
    [InlineData("1", "3", "6")]
    [InlineData("2", "3", "5")]
    [InlineData("3", "3", "3")]
    [InlineData("-2", "2", "0")]
    public void RecursiveSumAddsAllTheNumbersFromNToM(string n, string m, string expected)
        => Assert.Equal(
            ["Enter number n: ", "Enter number m: ", expected],
            ConsoleRunner.Run("RecursiveSum", n, m));

    [Fact]
    public void RecursiveSumReturnsNWhenNIsGreaterThanM()
        => Assert.Equal("5", ConsoleRunner.Run("RecursiveSum", "5", "3")[^1]);

    [Theory]
    [InlineData("40", 3)]
    [InlineData("7", 0)]
    [InlineData("0", 0)]
    [InlineData("-8", 3)]
    public void CountDivisionsCountsHowManyTimesTheNumberCanBeDividedByTwo(string number, int expected)
        => Assert.Equal(
            ["Enter your number: ", $"Total number of divisions: {expected}"],
            ConsoleRunner.Run("CountDivisions", number));

    [Fact]
    public void CountDivisionsReturnsZeroForAFraction()
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            Assert.Equal("Total number of divisions: 0", ConsoleRunner.Run("CountDivisions", "4.5")[^1]);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
