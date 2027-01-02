namespace Tests;

public class ProgramTests_ByAsyncReturnTest
{
    [Fact]
    public void WhenRunningConsoleAppByAsyncReturn_ThenExitCodeIsExpected()
    {
        // Act
        var exitCode = ConsoleAppTestHelper.RunConsoleAppAndGetExitCode("ByAsyncReturn");

        // Assert
        Assert.Equal(4, exitCode);
    }
}
