namespace Tests;

public class LoopsTests
{
    private static readonly string[] Questions = ["Enter the integer n number:", "Enter the integer m number:"];

    [Theory]
    [InlineData("WhileLoop", "5", "25", "Sum from n to m is 315")]
    [InlineData("ForLoopSum", "98", "327", "Sum from n to m is 48875")]
    [InlineData("DoWhileLoop", "24", "38", "The sum from n to m is 465")]
    public void SumLoopsPrintTheSumFromNToM(string project, string n, string m, string expected)
        => Assert.Equal([.. Questions, expected], ConsoleRunner.Run(project, n, m));

    [Theory]
    [InlineData("WhileLoop", "Sum from n to m is 0")]
    [InlineData("ForLoopSum", "Sum from n to m is 0")]
    [InlineData("DoWhileLoop", "The sum from n to m is 25")]
    public void OnlyTheDoWhileBodyRunsWhenNIsGreaterThanM(string project, string expected)
        => Assert.Equal([.. Questions, expected], ConsoleRunner.Run(project, "25", "5"));

    [Fact]
    public void ASumThatIsTooLargeForAnIntIsWrong()
        => Assert.Equal("Sum from n to m is 705082704", ConsoleRunner.Run("ForLoopSum", "1", "100000")[^1]);

    [Fact]
    public void ForLoopCountdownPrintsTheNumbersFromNToOne()
    {
        var lines = ConsoleRunner.Run("ForLoopCountdown", "10");

        Assert.Equal(
            ["Enter number n that is greater than 1: ", "10", "9", "8", "7", "6", "5", "4", "3", "2", "1"],
            lines);
    }

    [Theory]
    [InlineData("10", 30)]
    [InlineData("11", 30)]
    [InlineData("4", 6)]
    [InlineData("3", 2)]
    [InlineData("2", 2)]
    [InlineData("1", 0)]
    public void DoWhileEvenNumbersPrintsTheSumOfTheEvenNumbers(string n, int expected)
    {
        var lines = ConsoleRunner.Run("DoWhileEvenNumbers", n);

        Assert.Equal(["Enter the upper border number n: ", $"Sum of all the even numbers to n is {expected}"], lines);
    }
}
