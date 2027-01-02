namespace Tests;

public class ProgramTests_WithoutErrorHandlingTest
{
    [Fact]
    public void WhenRunningConsoleAppWithoutErrorHandling_ThenExitCodeDependsOnOperatingSystem()
    {
        // Arrange
        // Windows returns 0xE0434352. Linux and macOS abort with SIGABRT, which is reported as 128 + 6.
        var expectedExitCode = OperatingSystem.IsWindows() ? -532462766 : 134;

        // Act
        var exitCode = ConsoleAppTestHelper.RunConsoleAppAndGetExitCode("WithoutErrorHandling");

        // Assert
        Assert.Equal(expectedExitCode, exitCode);
    }
}
