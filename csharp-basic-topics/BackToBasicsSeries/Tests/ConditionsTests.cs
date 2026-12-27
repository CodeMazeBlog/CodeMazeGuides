namespace Tests;

public class ConditionsTests
{
    [Theory]
    [InlineData("92", "36", "The greater number is 92")]
    [InlineData("36", "92", "The greater number is 92")]
    [InlineData("36", "36", "The greater number is 36")]
    public void GreaterNumberPrintsTheGreaterNumberOrTheSecondOneWhenEqual(string first, string second, string expected)
    {
        var lines = ConsoleRunner.Run("GreaterNumber", first, second);

        Assert.Equal(["Enter the first number: ", "Enter the second number: ", expected], lines);
    }

    [Theory]
    [InlineData("r")]
    [InlineData("g")]
    [InlineData("o")]
    [InlineData("x")]
    public void ElseIfExamplePrintsTheStringForAnySingleCharacter(string color)
    {
        var lines = ConsoleRunner.Run("ElseIfExample", "This is my random string", color);

        Assert.Equal(
            [
                "Enter your random string: ",
                "Choose your color: r for Red, g for Green, o for Other",
                "This is my random string"
            ],
            lines);
    }

    [Theory]
    [InlineData("")]
    [InlineData("red")]
    public void ElseIfExampleFailsWhenTheColorIsNotASingleCharacter(string color)
    {
        var exception = Assert.Throws<FormatException>(
            () => ConsoleRunner.Run("ElseIfExample", "This is my random string", color));

        Assert.Equal("String must be exactly one character long.", exception.Message);
    }

    [Theory]
    [InlineData("49", "245")]
    [InlineData("50", "250")]
    [InlineData("51", "153")]
    [InlineData("68", "136")]
    public void NestedConditionsMultipliesByFiveUpToFiftyAndByTwoOrThreeAbove(string number, string expected)
    {
        var lines = ConsoleRunner.Run("NestedConditions", number);

        Assert.Equal(["Enter your number: ", expected], lines);
    }

    [Theory]
    [InlineData("1", "Number of days is 31")]
    [InlineData("12", "Number of days is 31")]
    [InlineData("9", "Number of days is 30")]
    [InlineData("2", "Number of days is 28 or 29")]
    [InlineData("13", "Your number is not between 1 and 12")]
    [InlineData("0", "Your number is not between 1 and 12")]
    public void DaysInMonthPrintsTheNumberOfDays(string month, string expected)
    {
        var lines = ConsoleRunner.Run("DaysInMonth", month);

        Assert.Equal(["Enter the month number from 1 to 12", expected], lines);
    }
}
