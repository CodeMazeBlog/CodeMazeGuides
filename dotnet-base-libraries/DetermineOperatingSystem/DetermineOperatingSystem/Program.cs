using System.Runtime.InteropServices;
using DetermineOperatingSystem;

var myOwnOperatingSystem = OSPlatform.Create("MyOwnOperatingSystem");

var basePathResolver = new BasePathResolver(new OsPlatformResolver());
var basePath = basePathResolver.GetBasePath(myOwnOperatingSystem);
Console.WriteLine($"Base Path: {basePath}");

// From .NET 5 and later:
bool isWindows = OperatingSystem.IsWindows();
bool isMacOs = OperatingSystem.IsMacOS();
bool isLinux = OperatingSystem.IsLinux();
Console.WriteLine($"OS is Windows: {isWindows}");
Console.WriteLine($"OS is MacOS: {isMacOs}");
Console.WriteLine($"OS is Linux: {isLinux}");

// Name and version of the operating system:
Console.WriteLine($"Description: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Architecture: {RuntimeInformation.OSArchitecture}");
Console.WriteLine($"Platform: {Environment.OSVersion.Platform}");
Console.WriteLine($"Version: {Environment.OSVersion.Version}");

if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
{
    Console.WriteLine("Windows 11 or newer");
}