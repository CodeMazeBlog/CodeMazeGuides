using ExplicitImplementation;
using InterfaceExamples;

namespace Tests;

public class InterfacesTests
{
    [Fact]
    public void WhenInterfaceExamplesRuns_ThenEveryStepPrintsItsLines()
    {
        var lines = ConsoleRunner.Run("InterfaceExamples");

        Assert.Equal(
        [
            "Writing file in the XmlWriter class.",
            "Writing file in the JsonWriter class.",
            "Setting name in the XmlWriter class.",
            "Setting name in the JsonWriter class.",
            "Writing file in the XmlWriter class.",
            "Writing file in the XmlWriter class.",
            "Writing file in the XmlWriter class.",
            "Writing file in the JsonWriter class.",
            "Formatting file in the XmlWriter class."
        ], lines);
    }

    [Fact]
    public void WhenExplicitImplementationRuns_ThenTheInterfaceDecidesWhichMethodRuns()
    {
        var lines = ConsoleRunner.Run("ExplicitImplementation");

        Assert.Equal(["MethodExample from Interface1.", "MethodExample from Interface2."], lines);
    }

    [Fact]
    public void WhenAnInterfaceVariableHoldsAnObject_ThenTheObjectKeepsItsOwnClass()
    {
        IWriter writer = new JsonWriter();

        Assert.IsType<JsonWriter>(writer);
    }

    [Fact]
    public void WhenAClassImplementsAnInterface_ThenTheMemberIsPublicAndAbstractInTheInterface()
    {
        var method = typeof(IWriter).GetMethod("WriteFile")!;

        Assert.True(method.IsPublic);
        Assert.True(method.IsAbstract);
    }

    [Fact]
    public void WhenTwoInterfacesHaveTheSameMethod_ThenOnePublicMethodServesBoth()
    {
        var example = new OneMethodForBoth();

        example.MethodExample();
        ((Interface1)example).MethodExample();
        ((Interface2)example).MethodExample();

        Assert.Equal(3, example.Calls);
    }

    [Fact]
    public void WhenAStructureImplementsAnInterface_ThenItWorksWithTheFileWriter()
    {
        var calls = new List<string>();
        var fileWriter = new FileWriter(new StructureWriter(calls));

        fileWriter.Write();

        Assert.Equal(["structure"], calls);
    }

    [Fact]
    public void WhenTheBaseClassSetsTheName_ThenItPrintsItsOwnClassName()
    {
        var originalOut = Console.Out;
        using var output = new StringWriter();

        try
        {
            Console.SetOut(output);
            new FileBase().SetName();
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        Assert.Equal("Setting name in the FileBase class.", output.ToString().TrimEnd());
    }

    private class OneMethodForBoth : Interface1, Interface2
    {
        public int Calls { get; private set; }

        public void MethodExample() => Calls++;
    }

    private struct StructureWriter(List<string> calls) : IWriter
    {
        public void WriteFile() => calls.Add("structure");
    }
}
