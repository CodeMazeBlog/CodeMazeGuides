using System.Reflection;
using Newtonsoft.Json;

namespace CentrallyManagedProject;

public static class CentrallyManagedDependencyPresenter
{
    public static string? GetJsonVersion() => GetVersion(typeof(JsonConvert).Assembly);

    public static string? GetSerilogVersion() => GetVersion(typeof(Serilog.ILogger).Assembly);

    private static string? GetVersion(Assembly assembly)
        => assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
}