using System.Diagnostics;

var startInfo = new ProcessStartInfo()
{
    FileName = "ping",
    Arguments = "256.256.256.256"
};

using Process process = Process.Start(startInfo)!;

process.WaitForExit();

int exitCode = process.ExitCode;

Console.WriteLine($"Exit code: {exitCode}");

// The ping command returns different error codes across different operating systems.
return exitCode == 0 ? 0 : 1;
