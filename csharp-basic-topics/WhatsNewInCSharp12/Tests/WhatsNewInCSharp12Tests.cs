namespace Tests;

public class WhatsNewInCSharp12Tests
{
    [Fact]
    public void GivenPersonWithoutArguments_WhenCreated_ThenPrimaryConstructorSetsEmptyValues()
    {
        var person = new Person();

        Assert.Equal(string.Empty, person.FirstName);
        Assert.Equal(string.Empty, person.LastName);
        Assert.Equal(string.Empty, person.Address);
    }

    [Fact]
    public void GivenEmployee_WhenReset_ThenDerivedClassSeesTheChange()
    {
        var employee = new Employee("Jane", "Doe", "Main Street 1", 7);
        Assert.Equal("Jane Doe 7", employee.EmployeeIdentifier);

        employee.Reset();

        Assert.Equal("  7", employee.EmployeeIdentifier);
    }

    [Fact]
    public void GivenInlineArray_WhenConvertedToSpan_ThenLengthAndElementsAreAvailable()
    {
        var buffer = new IntBuffer();
        buffer[9] = 5;

        Span<int> elements = buffer;

        Assert.Equal(10, elements.Length);
        Assert.Equal(5, elements[^1]);
    }

    [Fact]
    public void GivenInlineArray_WhenAssigned_ThenElementsAreCopied()
    {
        var original = new IntBuffer();

        var copy = original;
        copy[0] = 99;

        Assert.Equal(0, original[0]);
        Assert.Equal(99, copy[0]);
    }

    [Fact]
    public void WhenProgramRuns_ThenEveryFeaturePrintsItsResult()
    {
        var originalOutput = Console.Out;
        using var output = new StringWriter();
        Console.SetOut(output);

        try
        {
            typeof(Person).Assembly.EntryPoint!.Invoke(null, [Array.Empty<string>()]);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        string[] expected =
        [
            "Name: ' '",
            "Identifier: '  7'",
            "33",
            "0, 1, 2, 3, 4, 5",
            "0 1 2 3 4 5 6 7 8 9 ",
            "10",
            "45",
            "6",
            "7",
            "Passed number: 5",
            "Passed number: 5",
            "Passed number: 5",
            "Passed number: 5",
            "3 elements, X is 1 and Y is 2",
            "Built with an alias",
            "Experimenting..."
        ];

        Assert.Equal(expected, output.ToString().TrimEnd().ReplaceLineEndings("\n").Split('\n'));
    }
}
