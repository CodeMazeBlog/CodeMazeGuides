using System.Runtime.InteropServices;
using StandardLibrary;

namespace Tests;

public class RuntimeReportTests
{
    [Fact]
    public void WhenReportIsCreated_ThenItNamesTheStandardTheLibraryWasCompiledFor()
    {
        var report = RuntimeReport.Create();

        Assert.StartsWith("Compiled for .NETStandard,Version=v2.0", report);
    }

    [Fact]
    public void WhenReportIsCreated_ThenItNamesTheRuntimeThatExecutesTheCode()
    {
        var report = RuntimeReport.Create();

        Assert.EndsWith($"running on {RuntimeInformation.FrameworkDescription}", report);
    }

    [Fact]
    public void WhenLibraryTargetsNetStandard_ThenItReferencesOnlyTheNetStandardAssembly()
    {
        var references = typeof(RuntimeReport).Assembly.GetReferencedAssemblies();

        var reference = Assert.Single(references);
        Assert.Equal("netstandard", reference.Name);
    }
}
