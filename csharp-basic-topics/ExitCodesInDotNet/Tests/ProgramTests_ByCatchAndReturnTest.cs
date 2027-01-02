namespace Tests;

public class ProgramTests_ByCatchAndReturnTest
{
    [Fact]
    public void WhenCatchingExceptionAndReturning_ThenExitCodeIsOurOwn()
    {
        // Act
        var exitCode = ConsoleAppTestHelper.RunConsoleAppAndGetExitCode("ByCatchAndReturn");

        // Assert
        Assert.Equal(1, exitCode);
    }
}
