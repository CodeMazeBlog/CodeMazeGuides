namespace InterceptorsInCSharp.Tests;

public class Tests
{
    [Test]
    public void GivenIInterceptTheGetTextMethod_WhenIRunTheProgram_ThenItShouldReturnTheValueFromTheInterceptingMethod()
    {
        //Arrange
        string expectedText = $"Hello, Code Maze!{Environment.NewLine}Greetings, Code Maze!{Environment.NewLine}";
        using var consoleTester = new ConsoleOutputTester();

        //Act
        typeof(Example).Assembly.EntryPoint!.Invoke(null, [Array.Empty<string>()]);
        var response = consoleTester.GetOutput();

        //Assert
        Assert.That(response, Is.EqualTo(expectedText));
    }

    [Test]
    public void GivenAProjectWithoutTheGenerator_WhenICallTheGetTextMethod_ThenItShouldReturnTheOriginalValue()
    {
        var text = new Example().GetText("Hello");

        Assert.That(text, Is.EqualTo("Hello, World!"));
    }
}
