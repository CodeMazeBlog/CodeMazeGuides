namespace Tests;

public class ProgramTests_ByExitCodeAndReturnTest
{
    [Fact]
    public void WhenSettingExitCodeAndReturning_ThenReturnValueWins()
    {
        // Act
        var exitCode = ConsoleAppTestHelper.RunConsoleAppAndGetExitCode("ByExitCodeAndReturn");

        // Assert
        Assert.Equal(0, exitCode);
    }
}
