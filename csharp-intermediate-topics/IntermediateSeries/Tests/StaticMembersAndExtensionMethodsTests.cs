using System.Reflection;
using ExtensionMethods;

namespace Tests;

public class StaticMembersAndExtensionMethodsTests
{
    private class Student
    {
        public string Name = "John";
    }

    // A static method can use the members of an object that comes in as a parameter.
    private static string GetName(Student student)
    {
        return student.Name;
    }

    [Fact]
    public void WhenStaticMethodsRuns_ThenItPrintsBothSquareRoots()
    {
        Assert.Equal(["2", "4"], ConsoleRunner.Run("StaticMethods"));
    }

    [Fact]
    public void WhenAStaticMethodGetsAnObject_ThenItCanUseItsMembers()
    {
        Assert.Equal("John", GetName(new Student()));
    }

    [Fact]
    public void WhenConstantsRuns_ThenItPrintsAllTheConstants()
    {
        Assert.Equal(["256", "Hello", "7", "168"], ConsoleRunner.Run("Constants"));
    }

    [Fact]
    public void WhenAFieldIsConst_ThenItIsStaticAndItsValueIsFixedAtCompileTime()
    {
        var field = typeof(Constants.TimeConstants).GetField("HoursInWeek")!;

        Assert.True(field.IsStatic);
        Assert.True(field.IsLiteral);
        Assert.Equal(168, field.GetRawConstantValue());
    }

    [Fact]
    public void WhenStaticClassExampleRuns_ThenTheStaticConstructorHasSetTheNumber()
    {
        Assert.Equal(["54"], ConsoleRunner.Run("StaticClassExample"));
    }

    [Fact]
    public void WhenAClassIsStatic_ThenItHasOnlyAStaticConstructor()
    {
        var type = typeof(StaticClassExample.TestClass);

        Assert.NotNull(type.TypeInitializer);
        Assert.Empty(type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
    }

    [Fact]
    public void WhenExtensionMethodsRuns_ThenBothMethodsGiveTheSameWord()
    {
        Assert.Equal(["Football", "Football"], ConsoleRunner.Run("ExtensionMethods"));
    }

    [Fact]
    public void WhenWeCallAnExtensionMethodThroughItsClass_ThenItIsAnOrdinaryStaticMethod()
    {
        Assert.Equal("Football", StringExtensions.FirstLetterUpperCase("football"));
    }

    [Fact]
    public void WhenWeCallAnExtensionMethod_ThenTheOriginalStringDoesNotChange()
    {
        string word = "football";

        word.FirstLetterUpperCase();

        Assert.Equal("football", word);
    }

    [Fact]
    public void WhenTheWordIsEmpty_ThenTheExtensionMethodThrows()
    {
        Assert.Throws<IndexOutOfRangeException>(() => "".FirstLetterUpperCase());
    }

    [Fact]
    public void WhenTheWordIsNull_ThenTheExtensionMethodThrows()
    {
        string? word = null;

        Assert.Throws<NullReferenceException>(() => word!.FirstLetterUpperCase());
    }
}
