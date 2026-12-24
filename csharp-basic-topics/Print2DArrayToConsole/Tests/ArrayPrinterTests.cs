namespace Tests;
using GenerateChessBoard;
using Xunit;

public class ArrayPrinterTests
{
    [Fact]
    public void Given2DArray_WhenPrinting_ThenColumnsAreAligned()
    {
        int[,] sales =
        {
            { 120, 85, 9 },
            { 1040, 7, 310 }
        };

        var output = CaptureOutput(() => ArrayPrinter.Print2DArray(sales));

        Assert.Equal(Lines("  120   85    9", " 1040    7  310"), output);
    }

    [Fact]
    public void Given2DArrayWithNull_WhenPrinting_ThenPrintsEmptyCell()
    {
        string?[,] names = { { "Ana", null }, { "Bo", "Eve" } };

        var output = CaptureOutput(() => ArrayPrinter.Print2DArray(names));

        Assert.Equal(Lines(" Ana    ", "  Bo Eve"), output);
    }

    [Fact]
    public void GivenJaggedArray_WhenPrinting_ThenPrintsEveryRowAtItsOwnLength()
    {
        int[][] weeklyOrders = [[5, 3, 8], [2], [7, 1]];

        var output = CaptureOutput(() => ArrayPrinter.PrintJaggedArray(weeklyOrders));

        Assert.Equal(Lines("5 3 8", "2", "7 1"), output);
    }

    [Fact]
    public void GivenChessBoard_WhenDisplaying_ThenPrintsEightRows()
    {
        var output = CaptureOutput(Print2DArrayChessBoard.Display);

        Assert.StartsWith(Lines(" R  N  B  Q  K  B  N  R ", " P  P  P  P  P  P  P  P "), output);
        Assert.Equal(8, output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    private static string Lines(params string[] lines) =>
        string.Concat(lines.Select(line => line + Environment.NewLine));

    private static string CaptureOutput(Action print)
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            print();
        }
        finally
        {
            Console.SetOut(original);
        }

        return writer.ToString();
    }
}
