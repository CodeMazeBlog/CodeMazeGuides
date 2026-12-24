using BreakAndContinueStatementsInCsharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests;

[TestClass]
public class UnitTests
{
    private static readonly string[][] _seats =
    [
        ["taken", "taken", "taken"],
        ["taken", "free", "taken"],
        ["free", "free", "free"]
    ];

    private readonly StringWriter _stringWriter = new();

    public UnitTests()
    {
        Console.SetOut(_stringWriter);
    }

    [TestMethod]
    public void WhenBreakLoopAt5IsCalled_ThenLoopStopsBefore5()
    {
        Program.BreakLoopAt5();

        AssertOutput(
            "Our current number is: 1",
            "Our current number is: 2",
            "Our current number is: 3",
            "Our current number is: 4");
    }

    [TestMethod]
    public void WhenContinueLoopForNonMultiplesOf3IsCalled_ThenOnlyMultiplesArePrinted()
    {
        Program.ContinueLoopForNonMultiplesOf3();

        AssertOutput(
            "3 is a multiple of 3",
            "6 is a multiple of 3",
            "9 is a multiple of 3");
    }

    [TestMethod]
    public void WhenReadingsHaveAGapAndAPeak_ThenGapIsSkippedAndPeakEndsTheLoop()
    {
        Program.SkipAndStopReadings([21, -999, 23, 40, 22]);

        AssertOutput("Temperature: 21", "Temperature: 23");
    }

    [TestMethod]
    public void WhenLabeledBreakRuns_ThenBothLoopsEnd()
    {
        Program.BreakOutOfNestedLoops(_seats);

        AssertOutput("First free seat: row 2, seat 2");
    }

    [TestMethod]
    public void WhenReturnRuns_ThenBothLoopsEnd()
    {
        Program.PrintFirstFreeSeat(_seats);

        AssertOutput("First free seat: row 2, seat 2");
    }

    [TestMethod]
    public void WhenLabeledContinueRuns_ThenOnlyFullRowsArePrinted()
    {
        Program.PrintFullRows(_seats);

        AssertOutput("Row 1 is full");
    }

    [TestMethod]
    public void WhenStopCommandArrives_ThenLabeledBreakEndsTheLoopAroundTheSwitch()
    {
        Program.RunCommands(["start", "status", "stop", "start"]);

        AssertOutput("Running start", "Running status", "Stopping");
    }

    private void AssertOutput(params string[] lines)
    {
        var expected = string.Concat(lines.Select(line => line + Environment.NewLine));

        Assert.AreEqual(expected, _stringWriter.ToString());
    }
}
