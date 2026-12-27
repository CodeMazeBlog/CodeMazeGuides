namespace Tests;

public class InputAndOutputTests
{
    [Fact]
    public void SumGeneratorPrintsTheSumOfTwoIntegers()
    {
        var lines = ConsoleRunner.Run("SumGenerator", "5", "28");

        Assert.Equal(["Write the first integer:", "Write the second integer:", "The result is 33"], lines);
    }

    [Theory]
    [InlineData("five")]
    [InlineData("4.5")]
    [InlineData("")]
    public void SumGeneratorFailsWhenTheInputIsNotAWholeNumber(string input)
    {
        var exception = Assert.Throws<FormatException>(() => ConsoleRunner.Run("SumGenerator", input, "28"));

        Assert.Equal($"The input string '{input}' was not in a correct format.", exception.Message);
    }

    [Fact]
    public void SumGeneratorFailsWhenTheNumberIsTooLargeForAnInt()
        => Assert.Throws<OverflowException>(() => ConsoleRunner.Run("SumGenerator", "2147483648", "28"));

    [Fact]
    public void SumGeneratorReadsAMissingLineAsZero()
        => Assert.Equal("The result is 5", ConsoleRunner.Run("SumGenerator", "5")[^1]);

    [Fact]
    public void FullNameGeneratorPrintsTheNamesSeparatedByASpace()
    {
        var lines = ConsoleRunner.Run("FullNameGenerator", "Jane", "Doe");

        Assert.Equal(["What is your first name:", "What is your last name:", "Your full name is: Jane Doe"], lines);
    }

    [Fact]
    public void FullNameGeneratorUsesEmptyTextWhenThereIsNoInput()
        => Assert.Equal("Your full name is:  ", ConsoleRunner.Run("FullNameGenerator")[^1]);
}
