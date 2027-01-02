using System.Reflection;
using Newtonsoft.Json;

namespace ProjectInSubfolder;

public static class SubfolderManagedDependencyPresenter
{
    public static string? GetJsonVersion() => GetVersion(typeof(JsonConvert).Assembly);

    private static string? GetVersion(Assembly assembly)
        => assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
}