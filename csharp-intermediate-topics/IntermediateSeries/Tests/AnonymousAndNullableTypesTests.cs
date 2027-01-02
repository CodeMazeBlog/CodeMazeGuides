using System.Globalization;

namespace Tests;

public class AnonymousAndNullableTypesTests
{
    private static string[] RunWithCulture(string project, string culture)
    {
        var original = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            return ConsoleRunner.Run(project);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void WhenAnonymousTypesRuns_ThenItPrintsTheObjectAndTheVariables()
    {
        var lines = RunWithCulture("AnonymousTypes", "en-US");

        Assert.Equal(["The name of myAnonymousObj is John, the age is 32", "15 example 987.32"], lines);
    }

    [Fact]
    public void WhenTheCultureHasADecimalComma_ThenTheMoneyHasAComma()
    {
        Assert.Equal("15 example 987,32", RunWithCulture("AnonymousTypes", "de-DE")[1]);
    }

    [Fact]
    public void WhenWeUseVar_ThenTheVariableHasTheTypeOfItsValue()
    {
        var number = 15;
        var word = "example";
        var money = 987.32;

        Assert.IsType<int>(number);
        Assert.IsType<string>(word);
        Assert.IsType<double>(money);
    }

    [Fact]
    public void WhenWeCreateAnAnonymousObject_ThenItsPropertiesHaveTheTypesOfTheirValues()
    {
        var type = new { Name = "John", Age = 32 }.GetType();

        Assert.Equal(typeof(string), type.GetProperty("Name")!.PropertyType);
        Assert.Equal(typeof(int), type.GetProperty("Age")!.PropertyType);
        Assert.False(type.GetProperty("Name")!.CanWrite);
        Assert.False(type.GetProperty("Age")!.CanWrite);
    }

    [Fact]
    public void WhenTheCompilerCreatesAnAnonymousType_ThenItGivesItANameWeCannotWrite()
    {
        var name = new { Name = "John", Age = 32 }.GetType().Name;

        Assert.Contains("<", name);
        Assert.Contains("AnonymousType", name);
    }

    [Fact]
    public void WhenTwoAnonymousObjectsHaveTheSameValues_ThenEqualsIsTrue()
    {
        var first = new { Name = "John", Age = 32 };
        var second = new { Name = "John", Age = 32 };

        Assert.True(first.Equals(second));
        Assert.False(first == second);
        Assert.Same(first.GetType(), second.GetType());
    }

    [Fact]
    public void WhenAQueryUsesSelect_ThenItCanReturnAnonymousObjects()
    {
        string[] words = ["one", "three"];

        var result = words.Select(word => new { Word = word, word.Length }).ToArray();

        Assert.Equal("three", result[1].Word);
        Assert.Equal(5, result[1].Length);
    }

    [Fact]
    public void WhenNullableTypesRuns_ThenItPrintsTheValues()
    {
        Assert.Equal(["200", "0", "234"], ConsoleRunner.Run("NullableTypes"));
    }

    [Fact]
    public void WhenANullableIntHasNoValue_ThenHasValueIsFalse()
    {
        int? number = null;

        Assert.False(number.HasValue);
        Assert.True(number == null);
    }

    [Fact]
    public void WhenANullableIntHasNoValue_ThenValueThrows()
    {
        int? number = null;

        Assert.Throws<InvalidOperationException>(() => number!.Value);
        Assert.Throws<InvalidOperationException>(() => (int)number!);
    }

    [Fact]
    public void WhenANullableIntHasNoValue_ThenWeCanChooseAnotherValue()
    {
        int? number = null;

        Assert.Equal(0, number ?? 0);
        Assert.Equal(-1, number ?? -1);
        Assert.Equal(0, number.GetValueOrDefault());
        Assert.Equal(5, number.GetValueOrDefault(5));
    }

    [Fact]
    public void WhenWeWriteAQuestionMark_ThenIntIsAnotherTypeButStringIsNot()
    {
        Assert.Equal(typeof(Nullable<int>), typeof(int?));
        Assert.NotEqual(typeof(int), typeof(int?));

        var property = typeof(NullableReference).GetProperty("Name")!;
        Assert.Equal(typeof(string), property.PropertyType);
    }

    public class NullableReference
    {
        public string? Name { get; set; }
    }
}
