using System.Diagnostics;
using ExecuteCliExample;

await RunOneCallExample();
await RunInvalidCommandExample();
await RunNativeExample();

static async Task RunOneCallExample()
{
    ProcessTextOutput result = await Process.RunAndCaptureTextAsync("dotnet", ["--version"]);

    Console.WriteLine($"ExitCode: {result.ExitStatus.ExitCode}");
    Console.WriteLine($"Output: {result.StandardOutput}");

    using CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));

    ProcessTextOutput info = await Process.RunAndCaptureTextAsync("dotnet", ["--info"], cts.Token);

    Console.WriteLine($"ExitCode: {info.ExitStatus.ExitCode}");
}

static async Task RunInvalidCommandExample()
{
    DotnetNativeWrapper native = new();
    var (exitCode, errorOutput) = await native.RunInvalidCommand();

    Console.WriteLine($"ExitCode: {exitCode}");
    Console.WriteLine($"ErrorLogs: \n{errorOutput}");
}

static async Task RunNativeExample()
{
    DotnetNativeWrapper native = new();

    native.OnStdOutput += (string chunk) => Console.WriteLine($"OUTPUT: {chunk}");
    native.OnStdErr += (string chunk) => Console.WriteLine($"ERROR: {chunk}");

    await native.ListProjects();
}
