using KitchenEntities;

namespace TopLevelStatementsInCSharpTests;

public class TopLevelStatementsTests
{
    [Fact]
    public void WhenRunTopLevelStatements_ThenPrintOutput()
    {
        var originalOutput = Console.Out;
        using var output = new StringWriter();
        Console.SetOut(output);

        var entryPoint = typeof(Fridge).Assembly.EntryPoint!;
        entryPoint.Invoke(null, [Array.Empty<string>()]);

        Console.SetOut(originalOutput);
        Assert.Contains("I'll freeze your food in", output.ToString());
    }

    [Fact]
    public void WhenRunTopLevelStatements_ThenReturnExitCodeAndReadArguments()
    {
        var originalOutput = Console.Out;
        using var output = new StringWriter();
        Console.SetOut(output);

        var entryPoint = typeof(Fridge).Assembly.EntryPoint!;
        var exitCode = entryPoint.Invoke(null, [new[] { "fish", "peas" }]);

        Console.SetOut(originalOutput);
        Assert.Equal(0, exitCode);
        Assert.StartsWith("Arguments: 2", output.ToString());
        Assert.Contains("The kitchen is closed!", output.ToString());
    }

    [Fact]
    public void WhenRunOldStyleMain_ThenPrintOutput()
    {
        var originalOutput = Console.Out;
        using var output = new StringWriter();
        Console.SetOut(output);

        Application.Program.Main([]);

        Console.SetOut(originalOutput);
        Assert.StartsWith("I'll freeze your food in", output.ToString());
    }

    [Fact]
    public void WhenCallMethodOfPartialProgram_ThenReturnMenu()
    {
        Assert.Equal("Fish and peas", Program.GetMenu());
    }

    [Fact]
    public void WhenReadEntryPoint_ThenProgramClassIsInGlobalNamespace()
    {
        var entryPoint = typeof(Fridge).Assembly.EntryPoint!;

        Assert.Equal("Program", entryPoint.DeclaringType!.FullName);
        Assert.NotEqual("Main", entryPoint.Name);
    }
}
