using BenchmarkDotNet.Attributes;
using GetNumberOfLinesInTextFile;

namespace GetNumberOfLinesInTextFileBenchmark;

[InProcess]
[MemoryDiagnoser(false)]
public class NumberOfLinesInTextFileBenchmark
{
    private string _fileName = string.Empty;

    [Params(1_000, 100_000)]
    public int NumberOfLines { get; set; }

    [GlobalSetup]
    public void CreateFile()
    {
        _fileName = Path.GetTempFileName();

        File.WriteAllLines(_fileName, Enumerable.Range(1, NumberOfLines).Select(i => $"This is line number {i} of the file."));
    }

    [GlobalCleanup]
    public void DeleteFile() => File.Delete(_fileName);

    [Benchmark]
    public int CountLinesUsingReadAllLines() => FileHelper.CountLinesUsingReadAllLinesMethod(_fileName);

    [Benchmark]
    public int CountLinesUsingStreamReader() => FileHelper.CountLinesUsingStreamReader(_fileName);

    [Benchmark]
    public int CountLinesUsingReadLines() => FileHelper.CountLinesUsingReadLinesMethod(_fileName);

    [Benchmark]
    public long CountLinesUsingBuffer() => FileHelper.CountLinesUsingBuffer(_fileName);
}
