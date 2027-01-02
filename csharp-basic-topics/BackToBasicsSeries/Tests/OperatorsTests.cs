namespace Tests;

public class OperatorsTests
{
    [Fact]
    public void EqualityComparesValuesOfNumbersAndStringsAndReferencesOfObjects()
        => Assert.Equal(["True", "True", "False", "True"], ConsoleRunner.Run("EqualityOperators"));

    [Fact]
    public void AllThreeLogicalConditionsAreTrue()
        => Assert.Equal(
            ["min number is 14", "The a variable is smaller than b or c", "a is less than b"],
            ConsoleRunner.Run("LogicalOperators"));

    [Fact]
    public void IncrementAndDecrementChangeTheVariableByOne()
        => Assert.Equal(["16", "17", "16"], ConsoleRunner.Run("IncrementAndDecrement"));

    [Fact]
    public void PrefixAndSuffixDecrementGiveDifferentResults()
        => Assert.Equal(["14", "14", "19", "20"], ConsoleRunner.Run("PrefixAndSuffixDecrement"));

    [Fact]
    public void PrefixAndSuffixIncrementGiveDifferentResults()
        => Assert.Equal(["16", "16", "21", "20"], ConsoleRunner.Run("PrefixAndSuffixIncrement"));

    [Fact]
    public void PlusAddsNumbersAndJoinsStrings()
    {
        Assert.Equal(10, 5 + 5);
        Assert.Equal("55", "5" + "5");
    }

    [Theory]
    [InlineData(7, 2, 3, 1)]
    [InlineData(-7, 2, -3, -1)]
    [InlineData(7, -2, -3, 1)]
    public void DivisionOfIntegersDropsTheFractionAndRemainderKeepsTheSignOfTheLeftNumber(
        int left, int right, int quotient, int remainder)
    {
        Assert.Equal(quotient, left / right);
        Assert.Equal(remainder, left % right);
    }

    [Theory]
    [InlineData(5, 4, 1, 2)]
    [InlineData(1, 1, 9, 9)]
    public void ArithmeticRunsBeforeTheComparison(int x, int a, int y, int z)
    {
        int b = 1;

        Assert.Equal(((x * a) - (8 * b)) > (y + (5 * z)), x * a - 8 * b > y + 5 * z);
    }

    // The variable changes before the assignment: with the opposite order the result would be 19.
    [Fact]
    public void SuffixDecrementChangesTheVariableBeforeTheAssignment()
    {
        int c = 20;
#pragma warning disable CS1717
        c = c--;
#pragma warning restore CS1717

        Assert.Equal(20, c);
    }

    [Fact]
    public void RecordsWithTheSameValuesAreEqual()
    {
        var first = new StudentRecord("John", 25);
        var second = new StudentRecord("John", 25);

        Assert.True(first == second);
        Assert.False(ReferenceEquals(first, second));
    }

    private record StudentRecord(string Name, int Age);
}
