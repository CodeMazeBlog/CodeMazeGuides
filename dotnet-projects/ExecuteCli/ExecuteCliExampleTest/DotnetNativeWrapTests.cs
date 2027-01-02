using System.ComponentModel;
using System.Diagnostics;
using ExecuteCliExample;

namespace ExecuteCliExampleTest;

public class DotnetNativeWrapperTests
{
    [Fact]
    public async Task WhenGetVersionIsInvoked_ThenVersionIsNotNull()
    {
        DotnetNativeWrapper wrapper = new();
        var version = await wrapper.GetVersion();

        Assert.NotNull(version);
    }

    [Fact]
    public async Task WhenRunInvalidCommandIsInvoked_ThenExitCodeIsNotZero()
    {
        DotnetNativeWrapper wrapper = new();
        var (exitCode, _) = await wrapper.RunInvalidCommand();

        Assert.NotEqual(0, exitCode);
    }

    [Fact]
    public async Task WhenRunInvalidCommandIsInvoked_ThenErrorIsNotEmpty()
    {
        DotnetNativeWrapper wrapper = new();
        var (_, error) = await wrapper.RunInvalidCommand();

        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public async Task WhenGetInfoIsInvoked_ThenNonEmptyDotnetSdkInfoIsReturned()
    {
        DotnetNativeWrapper wrapper = new();
        var info = await wrapper.GetInfo();

        Assert.Contains(".NET SDK", info);
    }

    [Fact]
    public async Task GivenSlowHandler_WhenListProjectsReturns_ThenNoLineArrivesLater()
    {
        var counter = 0;
        DotnetNativeWrapper wrapper = new();
        wrapper.OnStdOutput += _ =>
        {
            if (counter == 0)
                Thread.Sleep(2000);
            counter++;
        };
        await wrapper.ListProjects();

        var countAtReturn = counter;
        await Task.Delay(2500);

        Assert.True(countAtReturn > 0);
        Assert.Equal(countAtReturn, counter);
    }

    [Fact]
    public async Task GivenStdOutEventHandler_WhenListProjectsLineByLineIsInvoked_ThenHandlerIsCalledAtLeastOnce()
    {
        var counter = 0;
        DotnetNativeWrapper wrapper = new();
        wrapper.OnStdOutput += _ => counter++;
        await wrapper.ListProjectsLineByLine();

        Assert.True(counter > 0);
    }

    [Fact]
    public void WhenFileDoesNotExist_ThenStartThrowsWin32Exception()
    {
        ProcessStartInfo startInfo = new() { FileName = "no-such-tool", CreateNoWindow = true };

        Assert.Throws<Win32Exception>(() => Process.Start(startInfo));
    }

    [Fact]
    public async Task GivenInvalidCommand_WhenRunAndCaptureTextAsyncIsInvoked_ThenExitCodeIsReturned()
    {
        var result = await Process.RunAndCaptureTextAsync("dotnet", ["invalid", "command"]);

        Assert.NotEqual(0, result.ExitStatus.ExitCode);
        Assert.False(string.IsNullOrWhiteSpace(result.StandardError));
    }
}
