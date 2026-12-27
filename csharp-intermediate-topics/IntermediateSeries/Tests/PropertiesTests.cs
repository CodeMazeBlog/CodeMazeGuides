using System.Reflection;

namespace Tests;

public class PropertiesTests
{
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void WhenPropertiesExampleRuns_ThenItPrintsBothNamesAndTheCheckedNumbers()
    {
        var lines = ConsoleRunner.Run("PropertiesExample");

        Assert.Equal(["John Doe", "David Dauni", "15", "0"], lines);
    }

    [Fact]
    public void WhenReadOnlyWriteOnlyPropertiesRuns_ThenItPrintsTheNameAndTheNewFullName()
    {
        var lines = ConsoleRunner.Run("ReadOnlyWriteOnlyProperties");

        Assert.Equal(["John", "John Dauni"], lines);
    }

    [Fact]
    public void WhenPropertyAccessibilityRuns_ThenTheClassItselfChangesTheName()
    {
        var lines = ConsoleRunner.Run("PropertyAccessibility");

        Assert.Equal(["John", "David"], lines);
    }

    [Fact]
    public void WhenAutoImplementedPropertiesRuns_ThenItPrintsBothNames()
    {
        var lines = ConsoleRunner.Run("AutoImplementedProperties");

        Assert.Equal(["John Doe", "David Dauni"], lines);
    }

    [Fact]
    public void WhenWeSetAProperty_ThenItsFieldGetsTheValue()
    {
        var student = new PropertiesExample.Student("John", "Doe");

        student.Name = "David";

        Assert.Equal("David", typeof(PropertiesExample.Student).GetField("_name", PrivateInstance)!.GetValue(student));
        Assert.Equal("David Doe", student.GetFullName());
    }

    [Fact]
    public void WhenXIsNegative_ThenTheSetBlockStoresZero()
    {
        var point = new PropertiesExample.Point();

        point.X = -1;
        Assert.Equal(0, point.X);

        point.X = 7;
        Assert.Equal(7, point.X);
    }

    [Fact]
    public void WhenAPropertyHasOnlyOneBlock_ThenTheOtherOneDoesNotExist()
    {
        var type = typeof(ReadOnlyWriteOnlyProperties.Student);

        Assert.False(type.GetProperty("Name")!.CanWrite);
        Assert.True(type.GetField("_name", PrivateInstance)!.IsInitOnly);
        Assert.False(type.GetProperty("LastName")!.CanRead);
    }

    [Fact]
    public void WhenTheSetBlockIsPrivate_ThenOnlyTheGetBlockIsPublic()
    {
        var name = typeof(PropertyAccessibility.Student).GetProperty("Name")!;

        Assert.True(name.GetMethod!.IsPublic);
        Assert.True(name.SetMethod!.IsPrivate);
    }

    [Fact]
    public void WhenAPropertyIsAutoImplemented_ThenTheCompilerCreatesAPrivateField()
    {
        var fields = typeof(AutoImplementedProperties.Student).GetFields(PrivateInstance);

        Assert.Equal(2, fields.Length);
        Assert.All(fields, field => Assert.True(field.IsPrivate));
    }
}
