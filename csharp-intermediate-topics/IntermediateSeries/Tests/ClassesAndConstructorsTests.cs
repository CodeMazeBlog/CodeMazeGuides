using System.Reflection;
using ClassesAndConstructors;

namespace Tests;

public class ClassesAndConstructorsTests
{
    private const BindingFlags AllInstanceMembers =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    // The same class as in the article before we write a constructor.
    public class StudentWithoutConstructor
    {
        public string? Name;
        public string? LastName;
        public int Age;

        public string GetFullName()
        {
            return Name + ' ' + LastName;
        }
    }

    [Fact]
    public void WhenClassesAndConstructorsRuns_ThenItPrintsOneSpaceAndTheFullName()
    {
        var lines = ConsoleRunner.Run("ClassesAndConstructors");

        Assert.Equal(["[ ]", "John Doe"], lines);
    }

    [Fact]
    public void WhenPartialClassesRuns_ThenBothPartsWorkAsOneClass()
    {
        var lines = ConsoleRunner.Run("PartialClasses");

        Assert.Equal(["John Doe"], lines);
    }

    [Fact]
    public void WhenAClassHasNoConstructor_ThenItsFieldsStartWithDefaultValues()
    {
        var student = new StudentWithoutConstructor();

        Assert.Null(student.Name);
        Assert.Null(student.LastName);
        Assert.Equal(0, student.Age);
    }

    [Fact]
    public void WhenBothFieldsAreNull_ThenGetFullNameReturnsOneSpace()
    {
        var fullName = new StudentWithoutConstructor().GetFullName();

        Assert.Equal(" ", fullName);
        Assert.NotEqual(string.Empty, fullName);
    }

    [Fact]
    public void WhenBothFieldsAreEmpty_ThenGetFullNameReturnsOneSpace()
    {
        Assert.Equal(" ", new Student().GetFullName());
    }

    [Fact]
    public void WhenWeCreateSeveralStudents_ThenTheyAreDifferentObjects()
    {
        Student student10 = new Student();
        Student student20 = new Student();
        Student student30 = new Student();

        Assert.NotSame(student10, student20);
        Assert.NotSame(student10, student30);
        Assert.NotSame(student20, student30);
    }

    [Fact]
    public void WhenAClassHasNoConstructor_ThenTheCompilerAddsAParameterlessOne()
    {
        var constructor = Assert.Single(typeof(StudentWithoutConstructor).GetConstructors(AllInstanceMembers));

        Assert.Empty(constructor.GetParameters());
    }

    [Fact]
    public void WhenAClassIsStatic_ThenItHasNoInstanceConstructor()
    {
        Assert.Empty(typeof(Math).GetConstructors(AllInstanceMembers));
    }

    [Fact]
    public void WhenAClassIsPartial_ThenTheCompiledTypeHasTheMembersOfBothFiles()
    {
        var type = typeof(PartialClasses.Student);

        Assert.Equal(2, type.GetConstructors().Length);
        Assert.NotNull(type.GetMethod("GetFullName"));
        Assert.NotNull(type.GetField("_name", AllInstanceMembers));
    }
}
