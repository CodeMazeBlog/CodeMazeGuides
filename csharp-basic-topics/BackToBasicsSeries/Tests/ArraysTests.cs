using System.Text.RegularExpressions;

namespace Tests;

public class ArraysTests
{
    [Fact]
    public void ArrayManipulationPrintsTheElementsOfEveryArray()
    {
        var lines = ConsoleRunner.Run("ArrayManipulation");

        string[] defaultValues = ["0", "True"];
        string[] initializedValues = ["4", "Red"];
        string[] valuesAddedWithIndexes = ["5", "7"];
        string[] forLoop = ["4", "5", "7", "8", "3"];
        string[] foreachLoop = ["4", "5", "7", "8", "3"];

        Assert.Equal([.. defaultValues, .. initializedValues, .. valuesAddedWithIndexes, .. forLoop, .. foreachLoop], lines);
    }

    [Fact]
    public void RandomArraySumPrintsEveryElementAndTheirSum()
    {
        var lines = ConsoleRunner.Run("RandomArraySum", "10");

        Assert.Equal(13, lines.Length);
        Assert.Equal("Enter an array capacity: ", lines[0]);

        var sum = 0;
        for (var i = 1; i <= 10; i++)
        {
            var match = Regex.Match(lines[i], $@"^The {i}\. element is (\d+)$");
            Assert.True(match.Success, lines[i]);

            var element = int.Parse(match.Groups[1].Value);
            Assert.InRange(element, 1, 100);
            sum += element;
        }

        Assert.Equal("", lines[11]);
        Assert.Equal($"The sum of all the elements is {sum}", lines[12]);
    }

    [Fact]
    public void RandomArraySumOfAnEmptyArrayIsZero()
    {
        var lines = ConsoleRunner.Run("RandomArraySum", "0");

        Assert.Equal(["Enter an array capacity: ", "", "The sum of all the elements is 0"], lines);
    }

    [Fact]
    public void RandomArraySumFailsForANegativeCapacity()
        => Assert.Throws<OverflowException>(() => ConsoleRunner.Run("RandomArraySum", "-1"));

    [Fact]
    public void ParamsMinimumPrintsTheSmallestNumberAndHandlesACallWithoutArguments()
    {
        var lines = ConsoleRunner.Run("ParamsMinimum");

        Assert.Equal(["The method received 3 numbers", "12", "There are no numbers to compare"], lines);
    }

    [Fact]
    public void TwoDimensionalArrayPrintsOnePositionAndThenRowByRow()
    {
        var lines = ConsoleRunner.Run("TwoDimensionalArray");

        Assert.Equal(["The number on the position [2, 1] is 1", "1", "5", "3", "8", "6", "1"], lines);
    }
}
