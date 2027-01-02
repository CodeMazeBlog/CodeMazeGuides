using ClassAgainstStructure;
using TimeStructure;

namespace Tests;

public class StructuresTests
{
    [Fact]
    public void WhenTimeStructureRuns_ThenFieldsWithoutAValueAreZero()
    {
        var lines = ConsoleRunner.Run("TimeStructure");

        Assert.Equal(
            [
                "Hours: 3, Minutes: 30, Seconds: 25",
                "Hours: 3, Minutes: 30, Seconds: 0",
                "Hours: 0, Minutes: 0, Seconds: 0"
            ],
            lines);
    }

    [Fact]
    public void WhenAMethodChangesItsParameter_ThenOnlyTheClassObjectChangesOutside()
    {
        var lines = ConsoleRunner.Run("ClassAgainstStructure");

        Assert.Equal(["10", "45", "10", "10"], lines);
    }

    [Fact]
    public void WhenImmutableStructureRuns_ThenANewValueReplacesTheOldOne()
    {
        var lines = ConsoleRunner.Run("ImmutableStructure");

        Assert.Equal(["10", "45"], lines);
    }

    [Theory]
    [InlineData(typeof(bool), "System.Boolean", true)]
    [InlineData(typeof(byte), "System.Byte", true)]
    [InlineData(typeof(char), "System.Char", true)]
    [InlineData(typeof(decimal), "System.Decimal", true)]
    [InlineData(typeof(double), "System.Double", true)]
    [InlineData(typeof(float), "System.Single", true)]
    [InlineData(typeof(int), "System.Int32", true)]
    [InlineData(typeof(long), "System.Int64", true)]
    [InlineData(typeof(object), "System.Object", false)]
    [InlineData(typeof(sbyte), "System.SByte", true)]
    [InlineData(typeof(short), "System.Int16", true)]
    [InlineData(typeof(string), "System.String", false)]
    [InlineData(typeof(uint), "System.UInt32", true)]
    [InlineData(typeof(ulong), "System.UInt64", true)]
    [InlineData(typeof(ushort), "System.UInt16", true)]
    public void WhenWeUseAKeyword_ThenItStandsForThisStructureOrClass(Type type, string name, bool isStructure)
    {
        Assert.Equal(name, type.FullName);
        Assert.Equal(isStructure, type.IsValueType);
        Assert.Equal(!isStructure, type.IsClass);
    }

    [Fact]
    public void WhenWeCopyAStructureVariable_ThenTheCopyIsIndependent()
    {
        var first = new TestStructure(10);
        var second = first;

        second.Number = 45;

        Assert.Equal(10, first.Number);
        Assert.Equal(45, second.Number);
    }

    [Fact]
    public void WhenWeCopyAClassVariable_ThenBothVariablesLeadToTheSameObject()
    {
        var first = new Test(10);
        var second = first;

        second.Number = 45;

        Assert.Equal(45, first.Number);
    }

    [Fact]
    public void WhenAStructureHasOnlyAConstructorWithParameters_ThenNewWithoutArgumentsStillWorks()
    {
        Assert.Equal(new Time(0, 0, 0), new Time());
        Assert.Equal(new Time(0, 0, 0), default(Time));
        Assert.Equal(new Time(0, 0, 0), new Time[3].Last());
        Assert.Null(typeof(Test).GetConstructor(Type.EmptyTypes));
    }

    [Fact]
    public void WhenAClassHasNoConstructor_ThenTheCompilerWritesOne()
    {
        Assert.NotNull(typeof(ClassWithoutConstructor).GetConstructor(Type.EmptyTypes));
        Assert.Equal(0, new ClassWithoutConstructor().Number);
    }

    [Fact]
    public void WhenAStructureHasItsOwnParameterlessConstructor_ThenOnlyNewCallsIt()
    {
        Assert.Equal(12, new Noon().Hours);
        Assert.Equal(0, default(Noon).Hours);
        Assert.Equal(0, new Noon[3].First().Hours);
    }

    private class ClassWithoutConstructor
    {
        public int Number { get; set; }
    }

    private struct Noon
    {
        public int Hours { get; }

        public Noon()
        {
            Hours = 12;
        }
    }
}
