using StringVsString;

namespace Tests;

public class StringVsStringUnitTest
{
    private static readonly DateTime _thursday = new(2026, 12, 24);

    [Fact]
    public void WhenComparingTypes_ThenKeywordAndClassNameAreTheSameType()
    {
        var (keyword, className) = Identifiers.GetTypes();

        Assert.Same(keyword, className);
        Assert.Equal("System.String", keyword.FullName);
    }

    [Fact]
    public void WhenCompilingBothVersions_ThenTheILIsIdentical()
    {
        var withKeyword = GetIL(nameof(SameType.WithKeyword));
        var withClassName = GetIL(nameof(SameType.WithClassName));

        Assert.Equal(withKeyword, withClassName);
    }

    [Fact]
    public void WhenMixingBothNames_ThenTheyWorkTogether()
    {
        Assert.Equal("hi there!", SameType.WithBoth());
    }

    [Fact]
    public void WhenUsingNamesAsIdentifiers_ThenTheCodeCompiles()
    {
        Assert.True(Identifiers.UseBothAsVariableNames(_thursday));
        Assert.Equal("String", Identifiers.GetClassName());
        Assert.Equal("Length", Identifiers.GetMemberName());
    }

    [Theory]
    [InlineData(typeof(Foo))]
    [InlineData(typeof(Bar))]
    public void WhenDeclaringAnEnum_ThenBothUnderlyingTypeNamesWork(Type enumType)
    {
        Assert.Equal(typeof(uint), Enum.GetUnderlyingType(enumType));
    }

    [Fact]
    public void WhenAliasRedefinesString_ThenOnlyTheClassNameChangesMeaning()
    {
        var (foo, bar) = ContextMatters.GetTypes();

        Assert.Equal(typeof(string), foo);
        Assert.Equal(typeof(int), bar);
    }

    [Fact]
    public void WhenTypeParameterIsNamedString_ThenItIsNotSystemString()
    {
        Assert.Equal(typeof(int), new GenericList<int>().GetItemType());
    }

    [Fact]
    public void WhenAMemberIsNamedString_ThenTheKeywordStillWorks()
    {
        Assert.Equal("Hello, today is Thursday. Goodbye", new MyClass().Example(_thursday));
        Assert.Equal("Hello, today is Thursday.", new MyClass<int>().Example(_thursday));
    }

    [Theory]
    [InlineData(typeof(string), false)]
    [InlineData(typeof(decimal), false)]
    [InlineData(typeof(int), true)]
    public void WhenCheckingForPrimitiveTypes_ThenStringIsNotOne(Type type, bool expected)
    {
        Assert.Equal(expected, type.IsPrimitive);
    }

    private static byte[] GetIL(string methodName) =>
        typeof(SameType).GetMethod(methodName)!.GetMethodBody()!.GetILAsByteArray()!;
}
