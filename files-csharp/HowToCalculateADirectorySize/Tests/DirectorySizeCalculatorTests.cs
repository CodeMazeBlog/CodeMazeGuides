using HowToCalculateADirectorySize;

namespace Tests;

public class DirectorySizeCalculatorTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("directory-size-");

    public DirectorySizeCalculatorTests()
    {
        var subFolder = _root.CreateSubdirectory("SubFolder");

        File.WriteAllBytes(Path.Combine(_root.FullName, "first.bin"), new byte[1000]);
        File.WriteAllBytes(Path.Combine(subFolder.FullName, "second.bin"), new byte[500]);
    }

    public static TheoryData<string> Methods => new("Enumeration", "Recursion", "Iteration", "Parallel");

    [Theory]
    [MemberData(nameof(Methods))]
    public void WhenDirectoryHasSubdirectories_ThenAllFilesAreCounted(string method)
    {
        Assert.Equal(1500, GetSize(method, _root));
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public void WhenDirectoryHasHiddenFile_ThenHiddenFileIsCounted(string method)
    {
        var hiddenFile = Path.Combine(_root.FullName, ".hidden.bin");
        File.WriteAllBytes(hiddenFile, new byte[7]);

        if (OperatingSystem.IsWindows())
        {
            File.SetAttributes(hiddenFile, FileAttributes.Hidden);
        }

        Assert.Equal(1507, GetSize(method, _root));
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public void WhenDirectoryDoesNotExist_ThenThrowsDirectoryNotFoundException(string method)
    {
        var missing = new DirectoryInfo(Path.Combine(_root.FullName, "Missing"));

        Assert.Throws<DirectoryNotFoundException>(() => GetSize(method, missing));
    }

    [Fact]
    public void WhenTopDirectoryOnly_ThenSubdirectoriesAreNotCounted()
    {
        var size = DirectorySizeCalculator.GetSizeByParallelProcessing(_root, SearchOption.TopDirectoryOnly);

        Assert.Equal(1000, size);
    }

    public void Dispose() => _root.Delete(recursive: true);

    private static long GetSize(string method, DirectoryInfo directory) => method switch
    {
        "Enumeration" => DirectorySizeCalculator.GetSizeWithEnumeration(directory),
        "Recursion" => DirectorySizeCalculator.GetSizeWithRecursion(directory),
        "Iteration" => DirectorySizeCalculator.GetSizeByIteration(directory.FullName),
        "Parallel" => DirectorySizeCalculator.GetSizeByParallelProcessing(directory),
        _ => throw new ArgumentOutOfRangeException(nameof(method))
    };
}
