namespace Tests;

public class ProgramTests_ByExitMethodInTryTest
{
    [Fact]
    public void WhenCallingExitInTryBlock_ThenFinallyBlockDoesNotRun()
    {
        // Act
        var path = ConsoleAppTestHelper.GetConsoleAppPath("ByExitMethodInTry");
        var (exitCode, output) = ConsoleAppTestHelper.RunProcess(path);

        // Assert
        Assert.Equal(1, exitCode);
        Assert.Contains("Working...", output);
        Assert.DoesNotContain("Cleaning up...", output);
    }
}
