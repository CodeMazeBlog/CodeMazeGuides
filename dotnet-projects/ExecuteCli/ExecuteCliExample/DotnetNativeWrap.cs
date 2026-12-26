using System.Diagnostics;

namespace ExecuteCliExample;

public delegate void OnChunkStreamHandler(string chunk);

public class DotnetNativeWrapper
{
    public event OnChunkStreamHandler? OnStdOutput;
    public event OnChunkStreamHandler? OnStdErr;

    public async Task<Version> GetVersion()
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = "dotnet",
            ArgumentList = { "--version" },
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using var proc = Process.Start(startInfo)
            ?? throw new InvalidOperationException("No new process was started.");

        var outputTask = proc.StandardOutput.ReadToEndAsync();
        var errorTask = proc.StandardError.ReadToEndAsync();
        await Task.WhenAll(outputTask, errorTask);
        await proc.WaitForExitAsync();

        return Version.Parse(await outputTask);
    }

    public async Task<(int exitCode, string? error)> RunInvalidCommand()
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = "dotnet",
            ArgumentList = { "invalid", "command" },
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using var proc = Process.Start(startInfo)
            ?? throw new InvalidOperationException("No new process was started.");

        var outputTask = proc.StandardOutput.ReadToEndAsync();
        var errorTask = proc.StandardError.ReadToEndAsync();
        await Task.WhenAll(outputTask, errorTask);
        await proc.WaitForExitAsync();

        return (proc.ExitCode, await errorTask);
    }

    public async Task<string> GetInfo()
    {
        var isWin = OperatingSystem.IsWindows();

        ProcessStartInfo startInfo = new()
        {
            FileName = isWin ? "cmd" : "bash",
            Arguments = isWin ? "/c \"info.bat\"" : "-c \"./info.sh\"",
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using var proc = Process.Start(startInfo)
            ?? throw new InvalidOperationException("No new process was started.");

        var outputTask = proc.StandardOutput.ReadToEndAsync();
        var errorTask = proc.StandardError.ReadToEndAsync();
        await Task.WhenAll(outputTask, errorTask);
        await proc.WaitForExitAsync();

        return await outputTask;
    }

    public async Task ListProjects()
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = "dotnet",
            ArgumentList = { "new", "list" },
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using Process proc = new() { StartInfo = startInfo };

        proc.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null)
                OnStdOutput?.Invoke(e.Data);
        };
        proc.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null)
                OnStdErr?.Invoke(e.Data);
        };

        proc.Start();
        proc.BeginOutputReadLine();
        proc.BeginErrorReadLine();

        await proc.WaitForExitAsync();
    }

    public async Task ListProjectsLineByLine()
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = "dotnet",
            ArgumentList = { "new", "list" },
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using var proc = Process.Start(startInfo)
            ?? throw new InvalidOperationException("No new process was started.");

        await foreach (var line in proc.ReadAllLinesAsync())
        {
            if (line.StandardError)
                OnStdErr?.Invoke(line.Content);
            else
                OnStdOutput?.Invoke(line.Content);
        }

        await proc.WaitForExitAsync();
    }
}
